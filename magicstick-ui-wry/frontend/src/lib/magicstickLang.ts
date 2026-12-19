// Editor support for the magicstick keymap language (see magicstick/docs/keymap-language.md):
// highlighting, autocompletion and hover help.
//
//   # comment
//   APPLE_KEY_EJECT = HID_KEY_DELETE          key = action
//   [APPLE_KEY_FN]                            section: applies while the header keys are held
//   HID_KEY_ARROW_UP = HID_KEY_PAGE_UP        key
//   HID_KEY_F5 = HID_KEY_GUI_LEFT+HID_KEY_H   modifier keys + one key
//   HID_KEY_F8 = HID_USAGE_CONSUMER_PLAY_PAUSE  media key
//   HID_KEY_2 = "€"    HID_KEY_S = "Hi there"    HID_KEY_W = U+26A0,U+FE0F   text (always quoted) or code points
//   HID_KEY_Q = "say \"hi\" in C:\\"          escapes in text: \" quote, \\ backslash
//   HID_KEY_INSERT = none                     disable the key
//   HID_KEY_CAPS_LOCK = layer(APPLE_KEY_FN)   layer key: sends nothing, acts as Fn for sections
//   HID_KEY_CAPS_LOCK = overload(APPLE_KEY_FN, HID_KEY_ESCAPE)   Esc when tapped, Fn when held
//   HID_KEY_ALT_RIGHT = layer(nav)   [nav]    named layer: lowercase name, a section and a key that turns it on
//   HID_KEY_A = HID_KEY_B  # swap             comment: '#' outside quotes, to the end of the line

import { autocompletion, CompletionContext, CompletionResult } from "@codemirror/autocomplete";
import { Extension, RangeSetBuilder } from "@codemirror/state";
import { Decoration, DecorationSet, EditorView, ViewPlugin, ViewUpdate, hoverTooltip } from "@codemirror/view";
import { KEYMAP_NAMES, KeymapNameKind } from "./keymapNames";

const KIND_BY_NAME = new Map<string, KeymapNameKind>(KEYMAP_NAMES.map(([name, kind]) => [name, kind]));

const APPLE_KEY_INFO: Record<string, string> = {
  APPLE_KEY_FN: "Apple Fn key (the logical Fn, after the Swap Fn/Ctrl setting). Use as a key to map, in a section header, e.g. [APPLE_KEY_FN], or in layer(APPLE_KEY_FN).",
  APPLE_KEY_EJECT: "Apple Eject key. Use as a key to map, in a section header or in layer(...).",
  APPLE_KEY_TOUCH_ID: "Apple Touch ID key. Use as a key to map, in a section header or in layer(...).",
  APPLE_KEY_LOCK: "Apple Lock key. Use as a key to map, in a section header or in layer(...).",
};

const NONE_INFO = "none: disables the key. Example: HID_KEY_INSERT = none";
const OVERLOAD_INFO =
  "overload(LAYER, KEY): while held, acts as LAYER for section headers (like layer()); tapped on its own, sends KEY on release. Example: HID_KEY_CAPS_LOCK = overload(APPLE_KEY_FN, HID_KEY_ESCAPE).";
const LAYER_INFO =
  "layer(KEY): the key sends nothing and, while held, acts as KEY for section headers. Example: HID_KEY_CAPS_LOCK = layer(APPLE_KEY_FN) makes Caps Lock a second Fn key.";

function infoFor(name: string, kind: KeymapNameKind): string {
  switch (kind) {
    case "apple":
      return APPLE_KEY_INFO[name] ?? `Apple key: ${name}`;
    case "modifier":
      return `Modifier key: ${name}. Can be mapped, used in a section header, or combined in an action, e.g. ${name}+HID_KEY_H.`;
    case "consumer":
      return `Media key: ${name}. Actions only, e.g. HID_KEY_F8 = ${name}.`;
    default:
      return `Key: ${name}`;
  }
}

const COMPLETIONS: { label: string; type: string; info: string }[] = [
  ...KEYMAP_NAMES.map(([name, kind]) => ({
    label: name,
    type: kind === "apple" ? "variable" : kind === "consumer" ? "function" : "constant",
    info: infoFor(name, kind),
  })),
  { label: "none", type: "keyword", info: NONE_INFO },
  { label: "layer", type: "keyword", info: LAYER_INFO },
  { label: "overload", type: "keyword", info: OVERLOAD_INFO },
];

const INFO_BY_LABEL = new Map(COMPLETIONS.map((c) => [c.label, c.info]));

// Named layers: lowercase names (key names are in capitals), except the keywords
const LAYER_NAME = /^[a-z][a-z0-9_]*$/;
const KEYWORDS = new Set(["none", "layer", "overload"]);
const isLayerName = (word: string) => LAYER_NAME.test(word) && !KEYWORDS.has(word);

function layerInfo(name: string): string {
  return `Named layer ${name}: its lines follow the [${name}] header, and a key turns it on with layer(${name}) or overload(${name}, KEY).`;
}

/// Layer names used in the document: in section headers and as the layer of layer() and overload()
function layerNamesIn(doc: string): string[] {
  const names = new Set<string>();
  for (const line of doc.split("\n")) {
    const code = line.replace(/"(?:[^"\\]|\\.)*"?/g, "").replace(/#.*/, "");
    const header = code.match(/^\s*\[([^\]]*)\]/);
    if (header) for (const part of header[1].split("+")) if (isLayerName(part.trim())) names.add(part.trim());
    for (const m of code.matchAll(/\b(?:layer|overload)\s*\(\s*([a-z][a-z0-9_]*)/g)) if (isLayerName(m[1])) names.add(m[1]);
  }
  return [...names];
}

function getWordAtPos(view: EditorView, pos: number): { word: string; from: number; to: number } | null {
  const line = view.state.doc.lineAt(pos);
  const offsetInLine = pos - line.from;
  const text = line.text;
  const start = text.slice(0, offsetInLine + 1).search(/\w+$/);
  if (start === -1) return null;
  const endMatch = text.slice(offsetInLine).match(/^\w+/);
  const end = endMatch ? offsetInLine + endMatch[0].length : offsetInLine + 1;
  const word = text.slice(start, end);
  if (!word) return null;
  return { word, from: line.from + start, to: line.from + end };
}

function magicstickHoverTooltip(view: EditorView, pos: number): { pos: number; end: number; create: () => { dom: HTMLElement } } | null {
  const at = getWordAtPos(view, pos);
  if (!at) return null;
  const info = INFO_BY_LABEL.get(at.word) ?? (isLayerName(at.word) ? layerInfo(at.word) : undefined);
  if (!info) return null;
  return {
    pos: at.from,
    end: at.to,
    create() {
      const div = document.createElement("div");
      div.className = "cm-tooltip-magicstick";
      div.textContent = info;
      div.style.padding = "4px 8px";
      div.style.maxWidth = "400px";
      div.style.fontSize = "12px";
      div.style.lineHeight = "1.4";
      return { dom: div };
    },
  };
}

function magicstickCompletions(context: CompletionContext): CompletionResult | null {
  const word = context.matchBefore(/\w*/);
  if (!word) return null;
  if (word.from === word.to && !context.explicit) return null;
  const layers = layerNamesIn(context.state.doc.toString())
    .filter((name) => name !== word.text)
    .map((name) => ({ label: name, type: "class", info: layerInfo(name) }));
  const options = [...layers, ...COMPLETIONS].filter((c) => c.label.toLowerCase().includes(word.text.toLowerCase()));
  return { from: word.from, options };
}

const commentDecoration = Decoration.mark({ class: "cm-comment" });
const keywordDecoration = Decoration.mark({ class: "cm-keyword" });
const appleKeyDecoration = Decoration.mark({ class: "cm-variable" });
const hidKeyDecoration = Decoration.mark({ class: "cm-hid-key" });
const modifierDecoration = Decoration.mark({ class: "cm-modifier" });
const consumerDecoration = Decoration.mark({ class: "cm-consumer" });
const textDecoration = Decoration.mark({ class: "cm-text" });
const layerNameDecoration = Decoration.mark({ class: "cm-layer-name" });

const DECORATION_BY_KIND: Record<KeymapNameKind, Decoration> = {
  key: hidKeyDecoration,
  modifier: modifierDecoration,
  consumer: consumerDecoration,
  apple: appleKeyDecoration,
};

type Mark = { from: number; to: number; deco: Decoration };

/// Marks for one line, in document order. Scans the line the way the firmware's tokenizer does:
/// '#' outside quotes starts a comment, text ends at the next unescaped quote.
function markLine(text: string, base: number): Mark[] {
  const marks: Mark[] = [];
  const mark = (from: number, to: number, deco: Decoration) => marks.push({ from: base + from, to: base + to, deco });
  const isNameChar = (c: string) => /[A-Za-z0-9_]/.test(c);

  let i = 0;
  while (i < text.length) {
    const c = text[i];

    // Comment, to the end of the line
    if (c === "#") {
      mark(i, text.length, commentDecoration);
      break;
    }

    // Text: up to the next unescaped quote (to the end of the line if there is none)
    if (c === '"') {
      let j = i + 1;
      while (j < text.length && text[j] !== '"') j += text[j] === "\\" ? 2 : 1;
      j = Math.min(j + 1, text.length);
      mark(i, j, textDecoration);
      i = j;
      continue;
    }

    // Code point: U+XXXX
    if (c === "U" && text[i + 1] === "+") {
      let j = i + 2;
      while (j < text.length && isNameChar(text[j])) j++;
      mark(i, j, textDecoration);
      i = j;
      continue;
    }

    // Name: a key, media key, Apple key, keyword or layer name
    if (isNameChar(c)) {
      let j = i + 1;
      while (j < text.length && isNameChar(text[j])) j++;
      const word = text.slice(i, j);
      const kind = KIND_BY_NAME.get(word);
      if (kind) mark(i, j, DECORATION_BY_KIND[kind]);
      else if (KEYWORDS.has(word)) mark(i, j, keywordDecoration);
      else if (isLayerName(word)) mark(i, j, layerNameDecoration);
      i = j;
      continue;
    }

    // Section header brackets
    if (c === "[" || c === "]") mark(i, i + 1, keywordDecoration);
    i++;
  }

  return marks;
}

const magicstickHighlightingPlugin = ViewPlugin.fromClass(
  class {
    decorations: DecorationSet;
    constructor(view: EditorView) {
      this.decorations = this.buildDecorations(view);
    }
    update(update: ViewUpdate) {
      if (update.docChanged || update.viewportChanged) {
        this.decorations = this.buildDecorations(update.view);
      }
    }
    buildDecorations(view: EditorView): DecorationSet {
      const builder = new RangeSetBuilder<Decoration>();
      const lines = view.state.doc.toString().split("\n");
      let offset = 0;
      for (const line of lines) {
        for (const mark of markLine(line, offset)) {
          if (mark.to > mark.from) builder.add(mark.from, mark.to, mark.deco);
        }
        offset += line.length + 1;
      }
      return builder.finish();
    }
  },
  { decorations: (v) => v.decorations }
);

export function magicstick(): Extension {
  return [
    magicstickHighlightingPlugin,
    autocompletion({ override: [magicstickCompletions] }),
    hoverTooltip(magicstickHoverTooltip),
  ];
}
