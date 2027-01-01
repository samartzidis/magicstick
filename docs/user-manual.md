# User Manual

![model](model.png)


|Label|Description|
|:---|:---|
|**A**|**Keyboard** connection, USB-C port.|
|**B**|**PC** connection, micro-USB port.|
|**C**|**BOOTSEL**/**RESET** button.|
|**D**|Operation **LED**|

## Connecting a Keyboard

### Wired Connection

This is the simplest mode of connection and your keyboard should just work by plugging it into the USB-C port of the device labelled **A** in the diagram. You will need a **USB-C to Lightning** cable, or a **USB-C to USB-C** cable if your keyboard has a USB-C port.

The micro-USB connection labelled **B** must be connected to one of your PC's USB ports.

### Bluetooth Connection

#### Connecting a Magic Keyboard (any Model except A1314)

Connecting any of these keyboards is pretty straightforward.

1. Remove any keyboard currently plugged-in to magicstick.

2. Turn the keyboard off and then on again.

   ![](20230928230341.png)

3. Plug the magicstick device to a USB port and keep it close to the keyboard. magicstick should discover the keyboard and pair with it. There is no PIN code entry required.

#### Connecting the Older [A1314](https://en.wikipedia.org/wiki/Apple_Wireless_Keyboard#/media/File:Apple-wireless-keyboard-aluminum-2007.jpg) Keyboard

The older A1314 keyboard has a little bit more complicated pairing process.

**Important:** Make sure that the magicstick device is first **reset to factory settings**, so that it holds no previous paired keyboard data in its internal memory, by following [these steps](#factory-resetting-the-device).

1. Remove any keyboard currently plugged-in to magicstick.
2. Turn the A1314 keyboard off by constantly pressing the right side button for a few seconds. You will see the green keyboard led powering off in a fading out fashion.
3. Turn the A1314 keyboard on by constantly pressing the right side button for a few seconds. Keep pressing it until the green led starts flashing. The keyboard is now in discovery mode.
4. (Unplug if plugged-in and) plug-in again your magicstick device to a PC USB port. magicstick will try to discover the keyboard. When the magicstick LED starts flashing non-stop, the keyboard is discovered and pairing has started. Immediately type **0000** (that is, four zeros) on the keyboard and press <kbd>Enter</kbd>.
5. The keyboard should be now paired and connected.
   If this process fails repeat from step 1.

## The magicstick-ui Windows Utility

![alt text](20251220132418.png)

The magicstick-ui utility runs in the Windows tray. Click its icon to open the app window, which has four tabs:

- **Device Info**: the keyboard's connection status and battery level (both when wired and over Bluetooth).
- **Device Settings**: the key swaps, turning Bluetooth off, and saving your settings and keymap to the device memory, see [Device Settings](#device-settings).
- **Device Keymap**: the keymap editor, see [Keymap Programming](#keymap-programming).
- **Application Settings**: whether the utility starts with Windows, and whether it starts minimized to the tray.

Right-click the tray icon and select **Exit** to close the utility.

The utility also types the characters and emojis that you program into your keymap (see [Typing Characters and Emojis](#typing-characters-and-emojis-windows-only)), so keep it running in the tray if you use them.

To download the magicstick-ui utility, see the [releases page](https://github.com/samartzidis/magicstick/releases).

## LED Status Reference

The LED is located at the diagram position marked **D**. The following table summarizes the various LED flashing states of the device:


|LED Status|Meaning|
|:---|:---|
|LED is **on**.|A keyboard is connected via wired or Bluetooth connection.|
|LED is **off**.|Device malfunction.|
|LED is **flashing** non-stop.|Bluetooth has initiated **pairing** mode. Depending on the keyboard model you may need to enter **0000** and press <kbd>Enter</kbd> on the keyboard to complete pairing or just wait, see [Connecting a Keyboard](#connecting-a-keyboard) for details.|
|**1 flash** and a pause.|**IDLE**. magicstick is operational but no keyboard is connected via wire connection or Bluetooth.|
|**2 flashes** and a pause.|**Bluetooth** **CONNECTING**. magicstick Bluetooth is trying to connect to an already paired keyboard via Bluetooth.|
|**3 flashes** and a pause.|**Bluetooth** **INQUIRING**. magicstick Bluetooth is in inquiry (aka discovery) mode trying to discover and pair with a suitable keyboard nearby.|

## Default Key Layout

When you connect your keyboard for the first time, the keys work as follows. The first two rows come from the **Swap Fn and Control** setting (on by default), the rest from the default keymap.


|Input Key(s)|Output Key|
|:---|:---|
|<kbd>Left Ctrl</kbd>|<kbd>Fn</kbd>|
|<kbd>Fn</kbd>|<kbd>Left Ctrl</kbd>|
|<kbd>⏏︎ Eject</kbd>, <kbd>🔒 Lock</kbd> or Touch ID|<kbd>Del</kbd>|
|<kbd>§</kbd>|<kbd>\`</kbd> (and the other way round, see [Remapping Keys](#remapping-keys))|
|<kbd>Fn</kbd> \+ <kbd>F1</kbd>|Brightness Down|
|<kbd>Fn</kbd> \+ <kbd>F2</kbd>|Brightness Up|
|<kbd>Fn</kbd> \+ <kbd>F6</kbd>|Sleep (Windows OS)|
|<kbd>Fn</kbd> \+ <kbd>F7</kbd>|Previous Track|
|<kbd>Fn</kbd> \+ <kbd>F8</kbd>|Play/Pause|
|<kbd>Fn</kbd> \+ <kbd>F9</kbd>|Next Track|
|<kbd>Fn</kbd> \+ <kbd>F10</kbd>|Mute|
|<kbd>Fn</kbd> \+ <kbd>F11</kbd>|Volume Down|
|<kbd>Fn</kbd> \+ <kbd>F12</kbd>|Volume Up|
|<kbd>Fn</kbd> \+ <kbd>Return</kbd>|<kbd>Insert</kbd>|
|<kbd>Fn</kbd> \+ <kbd>⌫</kbd>|<kbd>Del</kbd>|
|<kbd>Fn</kbd> \+ <kbd>P</kbd>|<kbd>Print Screen</kbd>|
|<kbd>Fn</kbd> \+ <kbd>S</kbd>|<kbd>Scroll Lock</kbd>|
|<kbd>Fn</kbd> \+ <kbd>B</kbd>|<kbd>Pause/Break</kbd>|
|<kbd>Fn</kbd> \+ <kbd>↑</kbd>|<kbd>Page Up</kbd>|
|<kbd>Fn</kbd> \+ <kbd>↓</kbd>|<kbd>Page Down</kbd>|
|<kbd>Fn</kbd> \+ <kbd>←</kbd>|<kbd>Home</kbd>|
|<kbd>Fn</kbd> \+ <kbd>→</kbd>|<kbd>End</kbd>|

The <kbd>⌥ Alt/Option</kbd> and <kbd>⌘ Cmd</kbd> keys are not swapped by default: <kbd>⌥ Alt/Option</kbd> acts as <kbd>Alt</kbd> and <kbd>⌘ Cmd</kbd> acts as the <kbd>Windows</kbd> key. To get the PC layout, with <kbd>Alt</kbd> next to the space bar, turn on **Swap Alt-Cmd** (see the next section).

## Device Settings

The **Device Settings** tab of the magicstick-ui utility has these settings:

- **Swap Fn and Control** (on by default): the <kbd>Left Ctrl</kbd> key acts as <kbd>Fn</kbd> and the <kbd>Fn</kbd> key acts as <kbd>Left Ctrl</kbd>.
- **Swap Alt-Cmd** (off by default): the <kbd>⌥ Alt/Option</kbd> and <kbd>⌘ Cmd</kbd> keys are swapped, on both sides of the keyboard.
- **Disable Bluetooth**: turns the magicstick Bluetooth chip off and only allows the wired connection, for instance in a high-security work environment. Once saved, this takes effect the next time magicstick is plugged in.

Click **Apply** to try out your changes; they take effect immediately. Then click **Save** under **Device Memory** to store them in the device, otherwise they are lost when magicstick is unplugged. **Save** stores your keymap as well.

Both swaps can also be written in the keymap, for example to swap the keys on one side only (see [Swaps in the Keymap](#swaps-in-the-keymap)). The swap settings are applied before the keymap, so use either a setting or keymap lines for a swap, not both: together they cancel each other out.

## Keymap Programming

The keymap decides what each key sends to the PC. With it you can:

- Remap physical keys, or disable them.
- Make keys send other keys or key combinations while <kbd>Fn</kbd> (or any other key or set of keys) is held.
- Turn a key you rarely use into a second <kbd>Fn</kbd> key, or into a layer key of its own.
- Send multimedia, brightness and power keys, from the HID Keyboard/Keypad and Consumer pages of the USB HID Usage Tables, totalling 200\+ keys and functions.
- Type Unicode characters, emojis and short pieces of text.
- Play a macro: several key presses, one after the other, from a single key.

For ready-made examples, see [Common Recipes](#common-recipes).

Open the **Device Keymap** tab in the magicstick-ui utility to see and edit the keymap. The editor completes key names as you type and explains a name when you point at it with the mouse.

- **Apply** checks the keymap and puts it to use immediately. If there is a mistake, the editor shows the line number and what is wrong, and the previous keymap stays active.
- **Save** under **Device Memory** in the **Device Settings** tab stores the keymap in the device, so that it survives unplugging.
- **Reload** shows the keymap that the device is currently using.
- **Load defaults** puts the default keymap into the editor. To go back to the default keymap, click **Load defaults**, then **Apply**, then **Save**. A [factory reset](#factory-resetting-the-device) also restores the default keymap, but clears your settings and Bluetooth pairing as well.

### How a Keymap is Written

This is the default keymap:

```
# Apple Eject, Touch ID and Lock keys act as Delete
APPLE_KEY_EJECT = HID_KEY_DELETE
APPLE_KEY_TOUCH_ID = HID_KEY_DELETE
APPLE_KEY_LOCK = HID_KEY_DELETE

# Apple ISO keyboards report the § and ` keys swapped
HID_KEY_EUROPE_2 = HID_KEY_GRAVE
HID_KEY_GRAVE = HID_KEY_EUROPE_2

[APPLE_KEY_FN]
HID_KEY_ARROW_UP = HID_KEY_PAGE_UP
HID_KEY_ARROW_DOWN = HID_KEY_PAGE_DOWN
HID_KEY_ARROW_LEFT = HID_KEY_HOME
HID_KEY_ARROW_RIGHT = HID_KEY_END
HID_KEY_P = HID_KEY_PRINT_SCREEN
HID_KEY_B = HID_KEY_PAUSE
HID_KEY_S = HID_KEY_SCROLL_LOCK
HID_KEY_ENTER = HID_KEY_INSERT
HID_KEY_BACKSPACE = HID_KEY_DELETE
HID_KEY_F1 = HID_USAGE_CONSUMER_BRIGHTNESS_DECREMENT
HID_KEY_F2 = HID_USAGE_CONSUMER_BRIGHTNESS_INCREMENT
HID_KEY_F6 = HID_USAGE_CONSUMER_SLEEP
HID_KEY_F7 = HID_USAGE_CONSUMER_SCAN_PREVIOUS
HID_KEY_F8 = HID_USAGE_CONSUMER_PLAY_PAUSE
HID_KEY_F9 = HID_USAGE_CONSUMER_SCAN_NEXT
HID_KEY_F10 = HID_USAGE_CONSUMER_MUTE
HID_KEY_F11 = HID_USAGE_CONSUMER_VOLUME_DECREMENT
HID_KEY_F12 = HID_USAGE_CONSUMER_VOLUME_INCREMENT
```

The rules are:

- Each line maps one key to an action: `KEY = ACTION`.

- Lines at the top, before any `[...]` line, always apply.

- A line in square brackets, such as `[APPLE_KEY_FN]`, starts a **section**. The lines below it apply only while the keys named in the brackets are held. Join several keys with `+`: `[APPLE_KEY_FN+HID_KEY_SHIFT_LEFT]` applies while <kbd>Fn</kbd> and <kbd>Left Shift</kbd> are both held.

- Several bracket lines directly after each other form one section that applies when any of them matches. For example, to cover both Shift keys:

  ```
  [APPLE_KEY_FN+HID_KEY_SHIFT_LEFT]
  [APPLE_KEY_FN+HID_KEY_SHIFT_RIGHT]
  ```

- Each section can appear only once. To add more <kbd>Fn</kbd> keys, add the lines to the existing `[APPLE_KEY_FN]` section: a second `[APPLE_KEY_FN]` line makes **Apply** show an error.

- When several sections apply, the one with the most held keys wins. So with the sections `[APPLE_KEY_FN]` and `[APPLE_KEY_FN+HID_KEY_SHIFT_LEFT]`, <kbd>Fn</kbd> \+ <kbd>Shift</kbd> \+ a key uses the second one if it maps that key, and the first one otherwise. The order of the sections in the keymap does not matter.

- Keys that the keymap does not mention work as normal.

- A `#` starts a comment, which runs to the end of the line and is ignored. A comment can be on a line of its own or after a mapping: `HID_KEY_CAPS_LOCK = HID_KEY_CONTROL_LEFT  # Caps Lock acts as Ctrl`.

- Key names must be written exactly as shown, in capitals.

**Key names** refer to key positions on a US keyboard, not the printed characters. For example, `HID_KEY_Y` is the key in the US Y position, which is labelled Z on a German keyboard. Your PC's keyboard layout decides which character a key types. The names are:


|Name|Keys|
|:---|:---|
|`HID_KEY_...`|Ordinary keys, for example `HID_KEY_A`, `HID_KEY_1`, `HID_KEY_F5`, `HID_KEY_ENTER`, `HID_KEY_ARROW_UP`, `HID_KEY_KEYPAD_1`, and the modifier keys `HID_KEY_CONTROL_LEFT`, `HID_KEY_SHIFT_LEFT`, `HID_KEY_ALT_LEFT`, `HID_KEY_GUI_LEFT` (the <kbd>⌘ Cmd</kbd>/<kbd>Windows</kbd> key) and their `_RIGHT` versions.|
|`APPLE_KEY_FN`, `APPLE_KEY_EJECT`, `APPLE_KEY_TOUCH_ID`, `APPLE_KEY_LOCK`|The Apple keys. Apple keys can only be used on the left side of `=`, in section headers, and as the layer in `layer(...)` and `overload(...)`.|
|`HID_USAGE_CONSUMER_...`|Multimedia, brightness and power keys, for example `HID_USAGE_CONSUMER_PLAY_PAUSE`. These can only be used on the right side of `=`.|

The [Device Settings](#device-settings) swaps are applied before the keymap, so key names mean the keys after the swaps: `APPLE_KEY_FN` is the key that acts as <kbd>Fn</kbd> after **Swap Fn and Control**, and with **Swap Alt-Cmd** on, the <kbd>⌘ Cmd</kbd> keys are `HID_KEY_ALT_LEFT` and `HID_KEY_ALT_RIGHT`.

The **action** on the right side of `=` can be:


|Action|Example|What it does|
|:---|:---|:---|
|A key|`HID_KEY_ARROW_UP = HID_KEY_PAGE_UP`|Sends the other key instead.|
|A key combination|`HID_KEY_F5 = HID_KEY_GUI_LEFT+HID_KEY_H`|Sends the keys together, here <kbd>Windows</kbd> \+ <kbd>H</kbd>, which starts Windows voice typing. A combination can have any number of modifier keys and one other key.|
|A multimedia key|`HID_KEY_F8 = HID_USAGE_CONSUMER_PLAY_PAUSE`|Sends the multimedia key.|
|Text, in double quotes|`HID_KEY_2 = "€"`|Types the characters, see [Typing Characters and Emojis](#typing-characters-and-emojis-windows-only).|
|`none`|`HID_KEY_INSERT = none`|Disables the key.|
|A layer key|`HID_KEY_CAPS_LOCK = layer(APPLE_KEY_FN)`|The key sends nothing itself and acts as the named key for sections, here as <kbd>Fn</kbd>. See [Layer Keys](#layer-keys).|
|Tap or layer|`HID_KEY_CAPS_LOCK = overload(APPLE_KEY_FN, HID_KEY_ESCAPE)`|Tapped on its own, sends the second key (here <kbd>Esc</kbd>); held with other keys, acts as a layer key. See [Layer Keys](#layer-keys).|
|A macro|`HID_KEY_F6 = macro(HID_KEY_HOME, HID_KEY_SHIFT_LEFT+HID_KEY_END)`|Presses several keys one after the other, here to select the current line. See [Macros](#macros).|

A key keeps the action it got when you pressed it until you release it. For example, if you press <kbd>Fn</kbd> \+ <kbd>↑</kbd> and release <kbd>Fn</kbd> first, the PC gets <kbd>Page Up</kbd> pressed and released, never a stray <kbd>↑</kbd>.

### Remapping Keys

On Apple keyboards with the international (ISO) layout, the PC receives the <kbd>§</kbd> key (red) and the <kbd>\`</kbd> key (blue) swapped:

![](20230928220051.png)

The default keymap swaps them back with these two lines:

```
HID_KEY_EUROPE_2 = HID_KEY_GRAVE
HID_KEY_GRAVE = HID_KEY_EUROPE_2
```

On US layout Apple keyboards these lines swap two keys that were correct to begin with. In that case, delete them, click **Apply** and then **Save** the configuration.

Any other key can be remapped the same way. For example, to make <kbd>Caps Lock</kbd> act as <kbd>Left Ctrl</kbd>:

```
HID_KEY_CAPS_LOCK = HID_KEY_CONTROL_LEFT
```

### Layer Keys

`layer(...)` turns a key into a layer key: while you hold it, the sections for the key named in the brackets apply, and the key itself sends nothing. For example, to make <kbd>Caps Lock</kbd> a second <kbd>Fn</kbd> key, so that <kbd>Caps Lock</kbd> \+ <kbd>↑</kbd> sends <kbd>Page Up</kbd> like <kbd>Fn</kbd> \+ <kbd>↑</kbd>:

```
HID_KEY_CAPS_LOCK = layer(APPLE_KEY_FN)
```

A layer key loses its own function: with this line, <kbd>Caps Lock</kbd> no longer turns on capital letters.

To give the key something to do when tapped, use `overload(...)` instead. The first name is the layer, the second the key to send when you tap the key on its own. This makes <kbd>Caps Lock</kbd> send <kbd>Esc</kbd> when tapped, and act as <kbd>Fn</kbd> when held together with other keys:

```
HID_KEY_CAPS_LOCK = overload(APPLE_KEY_FN, HID_KEY_ESCAPE)
```

The tap is sent when you release the key, and only if you pressed no other key in the meantime. To keep <kbd>Caps Lock</kbd> working as Caps Lock, write `overload(APPLE_KEY_FN, HID_KEY_CAPS_LOCK)`. The second key can also be a key combination, such as `HID_KEY_CONTROL_LEFT+HID_KEY_Z`.

To make a layer of your own, give it a name in lowercase letters, such as `nav`, and write a section for it: `[nav]`. This turns <kbd>Right Alt/Option</kbd> into a navigation key: hold it and use <kbd>J</kbd> <kbd>I</kbd> <kbd>K</kbd> <kbd>L</kbd> as arrow keys and <kbd>U</kbd> <kbd>O</kbd> as <kbd>Home</kbd> and <kbd>End</kbd>. Add <kbd>Shift</kbd> to select text.

```
HID_KEY_ALT_RIGHT = layer(nav)

[nav]
HID_KEY_J = HID_KEY_ARROW_LEFT
HID_KEY_I = HID_KEY_ARROW_UP
HID_KEY_K = HID_KEY_ARROW_DOWN
HID_KEY_L = HID_KEY_ARROW_RIGHT
HID_KEY_U = HID_KEY_HOME
HID_KEY_O = HID_KEY_END
```

Layer names can use lowercase letters, digits and `_`, and must start with a letter. Every layer needs both a section and a key that turns it on; if one is missing, for example because of a spelling mistake, **Apply** shows an error. A section can also combine a layer with keys or with another layer, such as `[nav+HID_KEY_SHIFT_LEFT]` or `[nav+symbols]`.

### Swaps in the Keymap

The [Device Settings](#device-settings) swaps can also be written in the keymap, which lets you change them, for example to swap the keys on one side only. Turn the matching setting off first, and add the lines at the top of the keymap, before the first `[...]` line.

The **Swap Alt-Cmd** setting is the same as these lines:

```
HID_KEY_ALT_LEFT = HID_KEY_GUI_LEFT
HID_KEY_GUI_LEFT = HID_KEY_ALT_LEFT
HID_KEY_ALT_RIGHT = HID_KEY_GUI_RIGHT
HID_KEY_GUI_RIGHT = HID_KEY_ALT_RIGHT
```

Keep only the first two lines to swap only the left <kbd>⌥ Alt/Option</kbd> and <kbd>⌘ Cmd</kbd> keys, or only the last two to swap only the right ones.

The **Swap Fn and Control** setting is the same as these lines, which use a [layer key](#layer-keys) for <kbd>Left Ctrl</kbd>:

```
APPLE_KEY_FN = HID_KEY_CONTROL_LEFT
HID_KEY_CONTROL_LEFT = layer(APPLE_KEY_FN)
```

### Typing Characters and Emojis (Windows-only)

> **Note:** This functionality only works on Windows OS and requires the magicstick-ui utility to be running in the tray. Most current programs, such as Notepad and Microsoft Word, accept these characters; some older programs may not.

To make a key type a character, write the character in double quotes after the `=`. The following lines, added to the `[APPLE_KEY_FN]` section, make <kbd>Fn</kbd> \+ <kbd>2</kbd> type **€** and <kbd>Fn</kbd> \+ <kbd>3</kbd> type **£**:

```
HID_KEY_2 = "€"
HID_KEY_3 = "£"
```

Emojis work the same way. To map <kbd>Fn</kbd> \+ <kbd>Y</kbd> to 👍 and <kbd>Fn</kbd> \+ <kbd>N</kbd> to 👎:

```
HID_KEY_Y = "👍"
HID_KEY_N = "👎"
```

You can also give the **hexadecimal Unicode code point** of a character, written as `U+` and the number. This is useful for characters that are hard to type or to see in the editor. Windows **Character Map** shows the code point of the selected character at the bottom of its window, and emoji websites such as [Emojipedia](https://emojipedia.org/) list the code points of each emoji.

```
HID_KEY_2 = U+20AC
HID_KEY_Y = U+1F44D
```

To make a key type several characters, put them all in the double quotes, or list several `U+` code points separated by commas, such as `U+1F44D,U+1F44E`. For example, <kbd>Fn</kbd> \+ <kbd>R</kbd> types the closing of an email and <kbd>Fn</kbd> \+ <kbd>X</kbd> types 👍👎:

```
HID_KEY_R = "Kind regards,"
HID_KEY_X = "👍👎"
```

Everything between the double quotes is typed exactly as written, so `HID_KEY_2 = "U+20AC"` types the letters U\+20AC rather than €, and `HID_KEY_3 = "#"` types # rather than starting a comment. To type a double quote inside the text, write `\"`, and for a backslash write `\\`. For example, `HID_KEY_Q = "say \"hi\""` types say "hi". A key can type up to 64 characters, at about 10 characters per second.

> **Warning:** Do not put passwords, PINs or other secrets in the keymap. The keymap is stored unencrypted in magicstick, and anyone who plugs it into a PC with the magicstick-ui utility can read it. The text is also typed into whichever window has focus when you press the key.

Text must always be in double quotes. If you forget them, for example `HID_KEY_A = 1`, clicking **Apply** shows an error. (To send the <kbd>1</kbd> key itself, write `HID_KEY_A = HID_KEY_1`.)

For a more complex example, to map:

<kbd>Fn</kbd> \+ <kbd>=</kbd> to the Unicode character **≠**

and

<kbd>Fn</kbd> \+ <kbd>Shift</kbd> \+ <kbd>=</kbd> to the Unicode character **±**

you need a section for <kbd>Fn</kbd> \+ <kbd>Shift</kbd> in addition to the `[APPLE_KEY_FN]` section:

```
[APPLE_KEY_FN]
HID_KEY_EQUAL = "≠"

[APPLE_KEY_FN+HID_KEY_SHIFT_LEFT]
[APPLE_KEY_FN+HID_KEY_SHIFT_RIGHT]
HID_KEY_EQUAL = "±"
```

(Your keymap already has an `[APPLE_KEY_FN]` section, so add the `HID_KEY_EQUAL = "≠"` line to it rather than writing a second one.)

### Macros

> **Note:** Macros need firmware version 4.2 or later. With earlier versions, **Apply** shows an error. See [Firmware Updates](#firmware-updates).

A macro presses several keys one after the other when you press a single key. Write the steps in the brackets of `macro(...)`, separated by commas. magicstick plays macros itself, so they work on any computer, without the magicstick-ui utility.

This line, added to the `[APPLE_KEY_FN]` section, makes <kbd>Fn</kbd> \+ <kbd>G</kbd> search the web for the text you have selected in your browser. It copies the text, opens a new tab, pastes the text there and presses <kbd>Enter</kbd>:

```
HID_KEY_G = macro(HID_KEY_CONTROL_LEFT+HID_KEY_C, 100ms, HID_KEY_CONTROL_LEFT+HID_KEY_T, 300ms, HID_KEY_CONTROL_LEFT+HID_KEY_V, HID_KEY_ENTER)
```

And this one makes <kbd>Fn</kbd> \+ <kbd>C</kbd> copy the selected text, switch to the previous window and paste the text there:

```
HID_KEY_C = macro(HID_KEY_CONTROL_LEFT+HID_KEY_C, 100ms, HID_KEY_ALT_LEFT+HID_KEY_TAB, 300ms, HID_KEY_CONTROL_LEFT+HID_KEY_V)
```

Each step can be:


|Step|Example|What it does|
|:---|:---|:---|
|A key or key combination|`HID_KEY_CONTROL_LEFT+HID_KEY_C`|Presses and releases it.|
|A multimedia key|`HID_USAGE_CONSUMER_MUTE`|Presses and releases it. It cannot be combined with other keys using `+`.|
|A pause|`300ms`|Waits before the next step, here for 300 milliseconds (1000ms is one second). Write it without a space.|
|A held key|`HID_KEY_ALT_LEFT(HID_KEY_TAB, 50ms, HID_KEY_TAB)`|Holds down the key or key combination before the brackets while the steps inside them are played.|

**Pauses** give the computer time to react, for example to open a new tab or switch windows. If a macro works only some of the time, add a pause or make it longer.

**Held keys** are for shortcuts where one key stays down while you press others. For example, <kbd>Fn</kbd> \+ <kbd>T</kbd> holds <kbd>Alt</kbd> and presses <kbd>Tab</kbd> twice, which switches to the window before the previous one:

```
HID_KEY_T = macro(HID_KEY_ALT_LEFT(HID_KEY_TAB, 50ms, HID_KEY_TAB))
```

Programs with two-part shortcuts are another use. In Visual Studio Code, <kbd>Ctrl</kbd> \+ <kbd>K</kbd>, <kbd>Ctrl</kbd> \+ <kbd>C</kbd> comments the selected lines and <kbd>Ctrl</kbd> \+ <kbd>K</kbd>, <kbd>Ctrl</kbd> \+ <kbd>U</kbd> uncomments them. These lines put the first on <kbd>Fn</kbd> \+ <kbd>/</kbd> and the second on <kbd>Fn</kbd> \+ <kbd>Shift</kbd> \+ <kbd>/</kbd>:

```
[APPLE_KEY_FN]
HID_KEY_SLASH = macro(HID_KEY_CONTROL_LEFT(HID_KEY_K, HID_KEY_C))

[APPLE_KEY_FN+HID_KEY_SHIFT_LEFT]
[APPLE_KEY_FN+HID_KEY_SHIFT_RIGHT]
HID_KEY_SLASH = macro(HID_KEY_CONTROL_LEFT(HID_KEY_K, HID_KEY_U))
```

(Your keymap already has an `[APPLE_KEY_FN]` section, so add the first `HID_KEY_SLASH` line to it rather than writing a second one.)

The brackets can also hold just a pause: `macro(HID_KEY_SPACE(500ms))` holds <kbd>Space</kbd> down for half a second.

Macros can also mix ordinary and multimedia keys. For example, <kbd>Fn</kbd> \+ <kbd>Q</kbd> mutes the sound and locks the PC:

```
HID_KEY_Q = macro(HID_USAGE_CONSUMER_MUTE, HID_KEY_GUI_LEFT+HID_KEY_L)
```

Good to know:

- A macro is played once each time you press its key, even if you keep the key held.
- Modifier keys that you are holding, such as <kbd>Shift</kbd>, do not affect the macro.
- What you type while a macro is playing is sent after it finishes.
- A macro can have up to 32 steps, and its pauses can add up to 5 seconds at most.
- Text in double quotes and Apple keys cannot be used in a macro.
- Like all [key names](#how-a-keymap-is-written), the names in a macro refer to key positions on a US keyboard. With another keyboard layout, a letter key may type a different letter.

> **Warning:** Do not write a password or PIN as a macro. As with text, anyone who plugs magicstick into a PC with the magicstick-ui utility can read it.

### Numeric Keypad Keys

Apple keyboards without a numeric keypad cannot type Windows Alt codes, which need the keypad digits: for example, holding <kbd>Alt</kbd> and typing 0169 on the keypad types ©. Unlike [Typing Characters and Emojis](#typing-characters-and-emojis-windows-only), Alt codes work without the magicstick-ui utility.

The following lines map <kbd>Fn</kbd> \+ <kbd>0 - 9</kbd> on the number row to the keypad keys <kbd>0 - 9</kbd>, and <kbd>Fn</kbd> \+ <kbd>N</kbd> to <kbd>Num Lock</kbd>. Add them to the `[APPLE_KEY_FN]` section:

```
HID_KEY_1 = HID_KEY_KEYPAD_1
HID_KEY_2 = HID_KEY_KEYPAD_2
HID_KEY_3 = HID_KEY_KEYPAD_3
HID_KEY_4 = HID_KEY_KEYPAD_4
HID_KEY_5 = HID_KEY_KEYPAD_5
HID_KEY_6 = HID_KEY_KEYPAD_6
HID_KEY_7 = HID_KEY_KEYPAD_7
HID_KEY_8 = HID_KEY_KEYPAD_8
HID_KEY_9 = HID_KEY_KEYPAD_9
HID_KEY_0 = HID_KEY_KEYPAD_0
HID_KEY_N = HID_KEY_NUM_LOCK
```

To type ©, hold <kbd>Alt</kbd> and <kbd>Fn</kbd>, type <kbd>0</kbd> <kbd>1</kbd> <kbd>6</kbd> <kbd>9</kbd> on the number row, then release <kbd>Alt</kbd>.

The keypad keys type digits only while Num Lock is on; with it off, they act as arrow keys, <kbd>Home</kbd>, <kbd>End</kbd> and so on. Press <kbd>Fn</kbd> \+ <kbd>N</kbd> to switch Num Lock on and off.

The examples in [Typing Characters and Emojis](#typing-characters-and-emojis-windows-only) also use <kbd>Fn</kbd> \+ <kbd>2</kbd>, <kbd>3</kbd> and <kbd>N</kbd>. A key can be mapped only once in a section, so if you use both, pick other keys for one of them.

### Common Recipes

Each recipe shows the lines to add to your keymap. Lines before a `[...]` line go at the top of the keymap.

**Turn off Caps Lock:**

```
HID_KEY_CAPS_LOCK = none
```

**Caps Lock as <kbd>Esc</kbd> when tapped, and as <kbd>Fn</kbd> when held** (see [Layer Keys](#layer-keys)):

```
HID_KEY_CAPS_LOCK = overload(APPLE_KEY_FN, HID_KEY_ESCAPE)
```

**<kbd>Fn</kbd> \+ <kbd>F3</kbd>, <kbd>F4</kbd> and <kbd>F5</kbd> do what their icons show:** <kbd>Fn</kbd> \+ <kbd>F3</kbd> (Mission Control) opens Task View, <kbd>Fn</kbd> \+ <kbd>F4</kbd> (Launchpad or Spotlight) opens Windows Search, and <kbd>Fn</kbd> \+ <kbd>F5</kbd> (dictation, on newer Magic Keyboards) starts Windows voice typing. Add these lines to the existing `[APPLE_KEY_FN]` section:

```
HID_KEY_F3 = HID_KEY_GUI_LEFT+HID_KEY_TAB
HID_KEY_F4 = HID_KEY_GUI_LEFT+HID_KEY_S
HID_KEY_F5 = HID_KEY_GUI_LEFT+HID_KEY_H
```

**Mac screenshot shortcut:** <kbd>⌘ Cmd</kbd> \+ <kbd>Shift</kbd> \+ <kbd>4</kbd> opens the Windows Snipping Tool (<kbd>Windows</kbd> \+ <kbd>Shift</kbd> \+ <kbd>S</kbd>) to capture part of the screen. This works with **Swap Alt-Cmd** off, and uses the left <kbd>⌘ Cmd</kbd> key:

```
[HID_KEY_GUI_LEFT+HID_KEY_SHIFT_LEFT]
[HID_KEY_GUI_LEFT+HID_KEY_SHIFT_RIGHT]
HID_KEY_4 = HID_KEY_GUI_LEFT+HID_KEY_SHIFT_LEFT+HID_KEY_S
```

## Firmware Updates

1. Download the **uf2** firmware file and the magicstick-ui utility **exe** file from the latest (or the desired) release on the [releases page](https://github.com/samartzidis/magicstick/releases). Every release has both files, named like magicstick.x.x.x\+release.xxxxxxx.**uf2** and magicstick-ui.x.x.x.**exe**. If your device already runs the firmware version in the uf2 file name (shown as **Product** on the utility's **Device Info** tab), you can skip steps 2 to 4.

2. Enter magicstick to [BOOTSEL mode](#entering-into-bootsel-mode).

3. Once magicstick is in BOOTSEL mode, a new **File Explorer** window will open in your desktop, titled: **RPI-RP2**. If this window doesn't open automatically, you can still open it manually in **File Explorer**:

   ![](20230927212729.png)

   ![](20230927212434.png)

4. Copy the downloaded **uf2** firmware file there. Once the copy completes, your magicstick device will automatically restart, running the new firmware.

5. If desired, you can now also run the downloaded magicstick-ui utility (from step 1) to control the device. The firmware and the utility work together when the first number of their versions matches, for example firmware 4.2.380 and utility 4.1.372.

### Keymaps from Earlier Firmware

Earlier firmware versions used a different keymap format, with rules such as `ch_key(...)`, `find_key(...)`, `label` and `goto`. That format is no longer supported. If your device still has such a keymap saved, it uses the default keymap after the firmware update. To keep your customizations, rewrite them in the format described in [Keymap Programming](#keymap-programming), **Apply** them and **Save** the configuration.

## Entering into BOOTSEL Mode

BOOTSEL is a special device mode that allows you to write new firmware to it. You should only need to do this to run a manual firmware update or downgrade.

To enter into BOOTSEL mode, unplug magicstick and then plug it in while the bootsel button is constantly pressed. This will enter the magicstick into bootsel mode.

## Factory Resetting the Device

You can reset your device's internal memory (programmed keys, Bluetooth pairing etc.) by following these steps:

Unplug the device. Plug it in and as soon as the green LED turns on (it is important to wait until it turns on before you press), press the BOOTSEL button and keep pressing it until the LED starts flashing. Now release the BOOTSEL button. The device's memory will be wiped out and the device will reboot.

It is important to press the BOOTSEL button **after** the LED turns on. If you press it before, the device will enter into BOOTSEL mode instead of resetting, which is not what you want in this case.

As soon as the device resets back to factory settings, it will lose all key remapping information, special keys configuration, as well as any Bluetooth pairing information if it was previously paired with a Bluetooth keyboard. Therefore it will immediately enter into Bluetooth discovery mode again, trying to find a suitable keyboard to pair with.