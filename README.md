
# KioskHelper

A WIP collection of utility scripts for building Unity kiosk applications. A kind of kiosk boilerplate. Some of what I'll be adding is pretty dated, and written in ActionScript, so I'm rewriting it as I go. 

**Note:** 
- 12/28 - Added a simple static input validator class.
- 12/27 - Simple UI Animator script has been added.
- 12/24 - Tab support is complete. You can now use the virtual keyboard for forms with multiple input fields.
- 12/21 - There are four example keyboards in the examples folder. Still TODO is to add a tab button to the keyboard to allow handling of multiple input fields.
- 12/18 - I just added the virtual keyboard and now have to work on some documentation for it as well as get a few example keyboards together. These will be different scenes found in the KioskHelper \ Examples folder.

If you happen to make updates, fixes, etc. Please open a PR so I can have a look and probably incorporate what you've done.

## What's Included

KioskHelper currently includes the following prefabs, scripts, and utilities. Note that there are a few more scripts within the KioskHelper \ Scripts \ Prefabs folder, but since those are intended for use by their associated prefabs, and not general use, they aren't listed here.

### KioskHelper \ Prefabs
- **Corner Clicker** - Configurable multi-corner click detection for hidden settings menus, app shutdown, and other kiosk controls.
- **Dialog Box** - Customizable modal dialog box.
- **Key** - A single key used by the Keyboard prefab.
- **Keyboard** - The default, base configuration, virtual keyboard.
- **Scene Transitioner** - Reusable horizontal and vertical wipe transitions between scenes.
- **Timer** - Configurable count-up and countdown timer with completion events.
- **Web Cam Photo** - Displays a live webcam feed and captures photos with optional flash and counter. Supports PNG, Base64 encoding, and saving captured images to disk.

### KioskHelper \ Scripts
- **Idle Detector** - Monitors user activity and triggers warning, idle, and activity events.
- **Input Validator** - Static class with validation for email addresses, phone numbers, zip codes, etc.
- **Persist Object** - Keeps GameObjects alive between scene changes while preventing duplicates.
- **Profanity Filter** - Multi-stage input filtering with character substitution and obfuscation detection.
- **Profanity Dictionary** - HashSet-based collection of nearly 300 words used by the profanity filter.
- **Scene Loader** - Asynchronously loads scenes with optional manual activation.
- **Simple UI Animator** - Adds customizable Show() and Hide() animations, with completion events, to UI objects.
- **Standard Controls** - Basic keyboard controls for toggling the mouse cursor and exiting the application.

### KioskHelper \ Scripts \ Utilities
- **Dialog Style** - Scriptable object that allows creating different dialog box styles.
- **Keyboard Config** - Scriptable object that allows creating an overall style for the virtual keyboard.
- **Keyboard Key Style** - Scriptable object that allows styling individual keys of the virtual keyboard.
- **Layout Group Visualizer** - Editor gizmo utility for visualizing Unity layout groups.
- **Test Profanity Filter** - A bunch of swears and non-swears to test the filter.

### KioskHelper \ Examples
- **keyboard_black_shallow** - Keyboard example scene using the black shallow texture. This one contains two fields to demonstrate Tab functionality.
- **keyboard_numpad** - Just the numpad entering a secret PIN.
- **keyboard_rainbow** - This one is the reason for most of the keyboard key assets in the examples folder. Just demonstrates a lot of customization.
- **keyboard_white_tall** - This one uses the white tall texture.

See below for detailed descriptions, setup instructions, and usage information for each component.

## Dependencies

KioskHelper requires:

- TextMeshPro
- Unity UI
- Input System
- DOTween - https://assetstore.unity.com/packages/tools/animation/dotween-hotween-v2-27676


## Installing

Install through the Unity Package Manager

Window > Package Management > Package Manager > Install package from git URL...

URL: https://github.com/dmennenoh/KioskHelper.git

**Note about DOTween:** If you're installing fresh then import DOTween into Unity from your assets and run the required setup. In the Utility Panel click the Create ASMDEF button. That will generate DOTween.Modules that Kiosk Helper needs to reference. If DOTWeen is already installed in your project go to Tools > Demigiant > DOTween Utility Panel and create the ASMDEF.


## Contact

Suggestions or whatever: dmennenoh95@gmail.com


## Components - Prefabs

**NOTE:** To make Unity place a prefab at the coordinates saved inside its root Transform when you drag it into the Hierarchy, enable "Use prefab asset position when dropping on the Hierarchy window" in your Scene View preferences. Enabling this setting restores Unity to the way it used to handle dragging in prefabs and not sure why this is off by default. So Edit > Preferences > Scene View > Enable 'Use prefab asset position when dropping on the Hierarchy window'
Now, when you drag a prefab like DialogBox into a canvas it will appear at screen center. You can, of course, just Alt-click the center anchor position in Anchor Settings, but enabling the preference is easier.

### Corner Clicker

**Description:** Old Reliable. Many times this was used to simply shutdown an app after four taps in the upper right corner. But you can require any number of taps in any corner, and use multiple corners. For instance two taps lower left, followed by two taps upper right could open a settings dialog. There is no set corner order - if UL and LR are both set to 2, it doesn't matter which corner you start in.

**Setup:**
1. Drag the CornerClicker prefab into your scene.
2. Set the number of click counts for each corner, in the Inspector.
3. Set the corner square size if you want, but the default (200) is pretty good for both 2K and 4K.
4. Use the Inspector to invoke a function in your code when the `cornerClickerActivated` event is raised.

**Note:** If you want to see the corners for scaling, etc. just select the four children in the prefab and set the Image component's alpha to something other than zero.

### Dialog Box

**Description:** A simple, but flexible modal dialog box that's easy to customize using scriptable objects. Includes some common icons (error, info, question, success, warning) that you can use, or add your own.

**Setup:**
1. Drag the DialogBox prefab into a Canvas. If it doesn't appear at center-screen have a look at the note at the start of this section. 
2. Set the width and height of the rectTransform to match your canvases reference resolution settings.
3. Scale the DialogRoot if necessary. It should be good if you're dropping into a 2K canvas, but if 4K you may want to change scale to 1.75 or so.
4. Create a new instance of a DialogStyle scriptable object: Create new asset > Kiosk Helper > Dialog Style. 
5. Configure the settings for the new style/data asset. 
6. Pass an instance of the new asset into the DialogControllers Show() method.

**Public Methods:**

- `Show(styleInstance, title, text, primaryButtonText, secondaryButtonText, callBackMethod)`    

If secondaryButtonText is omitted, or "" the secondary button will not be shown. If callBackMethod is omitted the dialog will just close once the button is pressed.

Regarding passing an instance of the style object. In your controller, or whatever script you're opening the dialog from you will have a reference to `DialogController` on the Dialog Box, in order to call `Show()` on it. Just add another reference for the DialogStye and hook it up in the inspector. Something like: `[SerializeField] private DialogStyle myStyle` Then, when you want to show the dialog you can pass `myStyle`. If you've got multiple styles either use an array: `[SerializeField] private DialogStyle[] myStyles` or list them individually, it's up to you.

**Example:** 
```c#
[SerializeField] private DialogController dc;
[SerializeField] private DialogStyle warningStyle;
[SerializeField] private DialogStyle infoStyle;

dc.Show(warningStyle, "NOTICE!", "Changes have not been saved", "OK", "Cancel", SaveDialogResult);
dc.Show(infoStyle, "Welcome", "Thanks for joining!", "OK");

private void SaveDialogResult(DialogResult result)
{
    Debug.Log($"Result: {result}"); //will print Primary, Secondary, Closed, or BackgroundClicked

    if(result == DialogResult.Primary)
    {
        //user clicked OK... don't save
    }
}
```

### Key

**Description:** The base key for all the keys on the virtual keyboard. The key itself is a Unity Button with the Target Graphic set to the keys 'highlighter' object. The highlighter is a UI Image placed over the background button graphic. In this manner you can use dark button graphics, such as the included black shallow key, while still being able to see tinting and highlighting effects. The base Key object also contains the Keyboard Key script that sets the character text for each key and allows for individual key styling by dropping in a Keyboard Key Style asset. See the Scripts \ Utilities section below for info on the Keyboard Key Style scriptable object.

### Keyboard

**Description:** A customizeable virtual keyboard to allow your users to enter emails, passwords, pins, etc. Like Corner Clicker, this is another that's been around for a long time. Though it started life in Flash and consisted of an editor that spit out XML files that were used by the client side to display the custom keyboard. While this still does the same thing, it's a full rewrite and customization is done through scriptable object assets instead of a separate editor. It also allows you to use multiple input fields, something the Flash version never did. But only because it never needed to. In a decade of making kiosks for events I never needed more than one input field. Anyway, the prefab consists of five key groups: MainKeys, NumPadKeys, SpaceBar, EmailKeys and Tab. Use the Inspector to activate or deactivate these groups in order to modify the base layout. For example, hide MainKeys, SpaceBar, EmailKeys and Tab to show only a numpad. 

The default keys use a standard Unity UI Image which defaults to white. This can be tinted, or overriden with an image by, using a Keyboard Config scriptable object asset. See the Scripts \ Utilities section below for info on the Keyboard Config scriptable object. Also see the keyboard scenes in the KioskHelper \ Examples folder for four different examples. Here's the default keyboard if you simply drag in the prefab and press Play:

<p align="center">
  <img src="https://i.imgur.com/XcCIBcN.png" width="800">
</p>
And here it is after you drag the KBDConfig_black_shallow asset into the Config slot within the Keyboard Controller.
<p align="center">
  <img src="https://i.imgur.com/BDcAifS.png" width="800">
</p>
This one uses the white shallow config along with a handful of individual Key Style assets.
<p align="center">
  <img src="https://i.imgur.com/Ic8tmPL.png" width="800">
</p>


**Setup:**
1. Drag the Keybord prefab into a Canvas and position it accordingly.
2. Create a new Keyboard Config asset and drag it into the Config slot of the Keyboard Controller attached to the Keyboard.
3. If you need to individually style any keys, create new Keyboard Key Style assets and drop into the Key Style overrides section of each individual key.
4. Create one, or more, TMP Input field(s) for the Keyboard to 'type' into.
5. For each input field, add an element to the Input Field List in the Input Controller, and drag the field reference into it. Whichever field is in position zero will have the focus first.
6. IMPORTANT: Within the Input Field > Control Settings section in the Inspector be sure and uncheck 'OnFocus - Select All'. If this is left selected you'll only be able to enter one character in the field - new characters will overwrite the selected character. This is because the controller sets focus on the field, and with this checked on, any text currently in the field is selected.
7. Also within the Keyboard Input Controller configure a function to call when the OnSubmit event is raised - ie Enter is pressed. The controller will call this function and pass it the current contents of the input field.

### Scene Transitioner

**Description:** A horizontal or vertical wipe transition. There are four different sets of masks you can use to modify the transition. These are located in the KioskHelper\Textures folder. Just replace the default maskL_30 and maskR_30 images within the maskL and maskR objects in the prefab. Be sure to maskL images in the maskL object and maskR images for the maskR object.

**Setup:**
1. Drag the prefab into a scene.
2. For a vertical transition uncheck Horizontal Transition in the Inspector.
2. Drag an image into the Transition Image parameter in the Inspector.
3. Optionally change the mask images as described above.
4. Call Show() and Hide() as necessary, on the SceneTransitionController component.
5. Optionally use the Inspector to invoke functions in your code when the `transitionHidden` and `transitionShowing` events are raised. 

**Note:** Add a SceneTransitioner prefab to *each* scene you want to transition in/out of.

### Timer

**Description:** A on screen timer that can display min:sec min:sec.tenths or min.sec.hundreths. It can count up or down and if counting down will raise `timerComplete` when the timer reaches zero. The text field is using the default Liberation Sans font in TMP. Change this in your scene as needed.

**Setup:**
1. Drag the Timer prefab into a Canvas object and position it accordingly.
2. See the note at the start of this section if the prefab appears off-screen initially. 
3. If you'll be counting down and want to listen for `timerComplete`, use the Inspector to invoke a function in your code.

**Public Methods:**

- `SetTimer(numSeconds = 0)`    Call this first, in order to set the timer.
- `StartTimer()`                Starts the timer counting up
- `StartCountdown()`            Starts the timer counting down to zero
- `PauseTimer()`                Pauses/Stops the timer
- `ResumeTimer()`               Resumes counting
- `ResetTimer()`                Resets the timer. If counting down the timer is set to the initial starting time, otherwise it's set to zero.

### Web Cam Photo

**Description:** This is another component that got a lot of use; I've made a lot of photo booths over the years. Allows you to easily capture and save photos, and features a built in 'flash' and countdown timer.

**Setup:**

1. Drag the prefab into an existing Canvas and adjust the width/height in it's rectTransform to match your canvas.

If you press play right now, you should see your web cam image appear, and also you will see the camera device names printed to the console. You can use these device names to fill in the device name field in the Inspector. Note I use 'contains' to do the check, so you can use something like 'C920' instead of the full 'HD Pro Webcam C920' that you might see listed.

2. Adjust the font, scale, and color of the countdown timer, if you're going to be using it.
3. Adjust the Camera settings in the Inspector - specifically you'll want to fill in the Device Name field and probably the requested width and height. 
4. Minimally, hook up the Photo Captured event, to call some function in your code, so that you know when a capture is ready. This is the only reliable way to know a photo is ready to be saved or further processed.
5. Once you receive the event, you can call `GetPhotoPng(), SavePhoto() or GetPhotoBase64()`

**Public Methods**
- `StartCamera()` - Starts the web cam. Called automatically if 'Show Camera on Start' is checked in the Inspector.
- `StopCamera()` - Stops the web cam. Called automatically when the prefab is disabled.
- `TakePhoto(bool flash)` - Immediately captures a photo. If flash is true, the flash image will show briefly when the image is captured. Raises PhotoCaptured if hooked up in the Inspector.
- `TakeTimedPhoto(bool flash)` - Captures a photo after displaying the counter. You can set the starting count in the prefab's Inspector. Default is 3 seconds. Raises PhotoCaptured if hooked up in the Inspector.
- `GetPhotoPNG()` - Returns the photo data as a png encoded byte array.
- `GetPhotoBase64()` - Returns the photo as a base 64 encoded string.
- `SavePhoto(string path = null)` - Saves the photo to the specified path. If no path is supplied the photo is saved in Application.persistentDataPath.

## Components - Scripts

### Idle Detector

**Description:** Use Idle Detector to monitor user activity - ie so you know when someone walks away. If no interaction has happened for a set time period, an `onIdle` event will be raised. You can also issue a `onWarning` n seconds before `onIdle` is fired, in order to present the user with something like a 'Are you still there?' dialog box. Finally, once `onIdle` has fired an `onActivity` event will be fired once interaction resumes. You can use this to stop a screen saver, etc.

**Setup:**
1. Add Idle Detector to a GameObject.
2. In the Inspector set the Idle time and Warning time. Warning time is the number of seconds before idle time.
3. Invoke events in your code that will be called when `onWarning`, `onIdle` or `onActivity` are raised.

**Public Methods**
- `Reset()` - Resets the activity time and flags.

### Input Validator

**Description:** This is a static class containing a few methods for validating user input.

**Setup:**
1. It's a static class so just add `using KioskHelper;` to your usings.
2. Call one of the public methods and pass it your input string.
3. Returns a bool - true if the input was valid.

**Public Methods:**
- `IsInteger(string input)` - returns true if input is an integer.
- `IsNumeric(string input)` - returns true if the input is numeric.
- `IsValidUSZipCode(string input)` - returns true if the input is a valid US zip code.
- `IsValidEmail(string input)` - returns true if input is a valid email address.
- `IsValidUSPhone(string input)` - returns true if input is a valid US phone number.
- `IsValidInternationalPhone(string input)` - returns true if input is a valid international phone number in E.164 format.

### Persist Object

**Description:** Uses `DontDestroyOnLoad()` in order to keep an object, and any children, alive between scene changes. Uses the standard singleton pattern in order to avoid making duplicates if the orignal scene is returned to.

**Setup:**
1. Add PersistObject to the GameObject you want to keep alive

### Profanity Dictionary

**Description:** A fairly comprehensive list of nearly 300 words. This is used by the Profanity Filter class. Contains all the three letter swears we could come up with, in order to also filter user initials.

### Profanity Filter

**Description:** Detects profanity and attempts to catch common methods of bypassing word filters, including leetspeak, inserted punctuation, whitespace, and wildcard substitutions. This is another one that was used on so many projects. Pretty much anytime you need to allow user input, it's not a bad idea to pass it through a profanity filter. 

**Setup:**
1. It's a static class so just add `using KioskHelper;` to your usings.
2. Call `ProfanityFilter.ContainsProfanity(stringToCheck)`
3. Returns a bool - true if profanity was found.

**Note:** If you find any false positives or negatives please let me know - dmennenoh95@gmail.com

### Scene Loader

**Description:**  Loads Unity scenes asynchronously and optionally waits for an external signal before activating the new scene.

**Setup:**
1. Add SceneLoader to a GameObject.
2. Call `LoadNewScene()` - with the target scene name.
3. Use `ActivateScene()` - when you're ready to activate the scene.

**Public Methods:**
- `LoadNewScene(string sceneName)` - Begins asynchronous scene loading.
- `ActivateScene()` - Allows the loaded scene to activate.

**Public Properties:**
- `IsLoading` - Indicates whether a scene is currently loading.
- `Progress` - Normalized loading progress from 0 to 1.

### Simple UI Animator

**Description:** Adds customizable, DOTween-powered Show() and Hide() animations to Unity UI objects. Animations can be configured independently for showing and hiding, allowing you to combine fade, scale, and position effects. Invokes `OnShowComplete` and `OnHideComplete` events for handling animation completion.

**Setup:**
1. Add the component to any UI Objects.
2. Configure the settings in the Inspector.
3. Get a reference to SimpleUIAnimator from your script and call the `Show()` & `Hide()` methods.
4. Optionally listen for `OnShowComplete` and `OnHideComplete` events.

### Standard Controls

**Description:** Super simple keyboard listener that allows a BA (Brand Ambassador) or other person manning the kiosk, to use the keyboard for simple control. Press F1 to toggle the mouse cursor. Press Esc to exit the application. 

**Setup:**
1. Simply drag onto any GameObject. 
2. Set hide cursor initially to false if you want to initially see the cursor. Hidden by default.


## Components - Scripts \ Utilities

### Dialog Style

**Description:** This is a scriptable object used for styling the dialog box prefab. Create an instance with Create New Asset > Kiosk Helper > Dialog Style 
Give it an appropriate name and change the configuration values as needed. Pass these to the dialog box's Show() method to have different dialog styles. Within the KioskHelper \ Textures folder are various 50x50 dialog icons you can  use to get started.

### Keyboard Config

**Description:** A scriptable object used for configuring the overall virtual keyboard style. There are three example configs included in the KioskHelper \ Examples folder: KBDConfig_blackShallow, KBDConfig_whiteShallow and KBDConfig_whiteTall. You can drop these in the Keyboards Keyboard Controller script to quickly swap the base style. Create an instance with Create New Asset > Kiosk Helper > Keyboard Config. Give it an appropriate name and set the config values as you like. Here is where you can set the key background image, tint colors, font, font sizes and any overall text nudges. There are three example key textures in the KioskHelper \ Textures folder: keyboardKey_black_shallow, keyboardkey_white_shallow and keyboardKey_white_tall. They are all 80x80 pngs. 

### Keyboard Key Style

**Description:** This scriptable object allows you to override the base config and set styling for individual keys. There are three of these assets in the KioskHelper \ Examples folder - and these are applied to the default Keyboard prefab.
key_mainEnterShiftBS: applied to the Enter, Shift and Backspace keys on the main keyboard. This bumps the primary font size down a bit and nudges the text up a bit so that it's centered on these keys.
key_numpadBackspace: this one applies an icon override. It replaces the text with a small backspace icon because the key size was too small for text on the numpad. It also overrides the icon tint, and applies black, since the default keyboard is white.
key_numpadEnter: this one just nudges the primay text up an additional 60 pixels in order to center it within the long vertical Enter key.

### Layout Group Visualizer

**Description:** A gizmos utility script that allows you to visualize padding, spacing, and child boundaries of whatever layout group (horizontal, vertical, grid) that you attach it to. Executes in the Editor only.

### Test Profanity Filter

**Description:** Simple script tests the filter by running a bunch of known words and phrases through it. 

**Setup:**
1. Just drag onto a gameObject and press play. Check Console window for the output.


## Components - Scripts \ Prefabs

1. `Corner Clicker` - This is the script attached to the Corner Clicker prefab.
2. `Dialog Controller` - This is the script attached to the DialogBox prefab - contains the DialogResult enum.
3. `Keyboard Controller` - This is attached the to the Keyboard prefab along with KeyboardInputController.
4. `Keyboard Input Controller` - Attached to the Keyboard prefab along with KeyboardController.
5. `Keyboard Key`  - This script is attached to the Key prefab.
6. `Scene Transition Controller` - This is the controller script for the SceneTransitioner prefab.
7. `Timer` - This is the timer script attached to the Timer prefab.
8. `WebCamPhoto` - This is the script attached to the WebCamPhoto prefab.