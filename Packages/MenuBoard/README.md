Package's Version: 0.1 - still a WIP

Drag prefab 'Assets/zachup100/MenuBoard/Prefabs/MenuBoardRoot' into your Hierarchy. I cannot be a child of any other GameObject or it will have weird displacement issues.
The Information below *may* be out of date, but it should still hold some relevent information.
If you have any questions feel free to DM me.

# 1 - Introduction
Thank you for using zachup100's MenuBoard system. This system is meant to be use as a tool for people to have some control over their world during runtime. From Teleporting, Summoning Objects, and having saved Locations to quickly teleport to. Which is all completely option to have! You can freely remove or add any buttons and menus! There will be information on how do this further on. This is one of my first major projects, working in C# and there may be bugs or issues.

# 2 - Installation
Heading to 'zachup100 > MenuBoard > Prefabs', you can simply drag the "MenuBoard" prefab into the scene. It may work best if it doesn't have a parent object. You can also optionally add the "MenuBoardOverlay". It's an optional add-on for MenuBoard.

# 3 - Dependencies
The only dependencies is TextMeshPro, and not having this imported first may have some issues.

# 4 - Configuring
There is a handful of options you configure. Viewing one of the objects: ("MenuBoard", "Networker", or "Controls"), you can see it's designed to try and be user-friendly as possible. Defaults should work just fine but provided to be changed to your liking. However you may need to assign "Spawnpoint" under "MenuBoard > General". and take a look at "MenuBoard > Permissions" as well.

# 5 - Permission System
The MenuBoard has it's own Permission System! The only flaw in this system is that it's based on VRChat User Display Names. VRChat does not have support for playerUserId and will probbaly never support this.
Looking at the Menu Board Settings component on the MenuBoard GameObject, you'll see the [ Permissions ] section. This is where you can Enable or Disable the permissions, as well as add your permitted users. Any DisplayName that matches the Client will allow them to access certain parts of your MenuBoard.

| Enable Permissions - If the MenuBoard will check for permissions for certain functions of the MenuBoard.
| Toggle Permisison - The MenuBoard will only show up if the Client is a Permitted User
| Permitted Users - This array holds all of the DisplayNames of Players who are able to access the full MenuBoard functions.

# 6 - Structure Requirement
While the MenuBoard system can be modularly used, the MenuBoard Structure is crucial to ensure it still works as intended when you add or remove custom menus and buttons. While some of this may be subject of change, as of right now if any of these are missing. The MenuBoard will throw an error and possible stop functioning completely.
| [GameObject] (Expected Components)

Structure:
| [MenuBoard] (Menu Board Settings; Menu Board)
| - [Canvas]
  | [Topbar]
  | - [Title] (TextMeshPro - Text (UI))
  | - [CloseButton] (Button; Close Board Proxy)
  | - [SidebarButton] (Button; Toggle Sidebar Button Proxy)
  | [Body]
  | [Sidebar]
  | [Footer]
  | - [PlayerCount] (TextMeshPro - Text (UI))
  | - [InstanceMaster] (TextMeshPro - Text (UI))