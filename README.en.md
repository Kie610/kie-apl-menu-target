[日本語版 / Japanese](README.md)

# kieAplMenuTarget

An NDMF plugin that lets you **place the AvatarPoseLibrary (HhotateA) menu wherever you want.**

It never touches APL itself.

## Why this exists

By default, APL's menu shows up at the top level of the avatar menu. APL does have its own way to change the position, but it requires **moving the `Avatar Pose Library` component itself into the menu hierarchy**, and MA Menu Install Target doesn't work for it.

If you structure many avatars in a single project, you generally want to keep the component where it lives in the hierarchy while still placing only the menu inside your menu tree. This tool separates the two.

### Why MA Menu Install Target doesn't work

APL generates a `ModularAvatarMenuInstaller` **during the build**. MA Menu Install Target references an existing Installer, so at edit time there is nothing for it to point to. On top of that, APL unconditionally moves the Installer inside its generated tree to the avatar root, so even if you specify a position in the hierarchy, it gets discarded.

## Usage

1. Prepare an **MA Menu Item** (Type: `SubMenu`, Menu Source: `Children`) or an **MA Menu Group** wherever you want the menu to appear.
2. Add `Add Component > Kie > kieAplMenuTarget` to **that same GameObject**.

That's it. The `Avatar Pose Library` component can stay wherever it already is.

`kieAplMenuTarget` must be placed on the **same GameObject** as the container. Placing it on a child object won't work — the detection only looks at the object the component itself sits on.

### Sending multiple libraries to different places

If you have two or more `Avatar Pose Library` components and want each in its own place, add as many targets as you need and fill each target's **Target Libraries** list with the GameObjects holding the libraries you want there. A target with anything in that list becomes selective: only the libraries you listed are moved to it.

**A target with an empty list acts as the catch-all**, taking every library that no other target claimed. That lets you pin down a few libraries and leave the rest together. Only one catch-all is honored — with more than one, the first in hierarchy order wins and a warning is issued. You can add as many selective targets as you like.

Leave the list empty and you get the original behaviour: one target receiving every library.

### Menu Item vs. Menu Group

APL's menu hierarchy is determined by the **Menu Name** field (slash-separated) on `Avatar Pose Library`. In other words, APL builds its own folder from its own name.

| Component attached | Result |
|---|---|
| MA Menu Item (`SubMenu`) | **Adds one extra level.** If APL's own name also has a hierarchy, you get a double nesting like `AvatarPoseLibrary > AvatarPoseLibrary > …` |
| MA Menu Group | Flows into the parent menu without adding a level. **Use this one normally** |

By default, choose **MA Menu Group**. You only need Menu Item when APL's menu name has no hierarchy of its own and you want to create one extra folder level.

Do not attach both to the same GameObject — MA will conflict between them.

During the build, the Console prints this line, giving the number of libraries moved and the path they were moved to. If the line is absent, the menu was not moved:

```
[kieAplMenuTarget] AvatarPoseLibrary 1 件を 'Menu/ポーズ' の下へ移しました
```

If the GameObject you attach it to isn't a menu container, it does nothing. The inspector shows a red warning with a button to add an MA Menu Item / MA Menu Group on the spot.

If the setup is invalid, a warning starting with `[kieAplMenuTarget]` appears in the Console. The build doesn't stop, so if the menu doesn't show up, check the Console first.

## How it works

APL already has a built-in path for positioning: if the **parent** of the `Avatar Pose Library` component is an MA Menu Group, or a SubMenu Menu Item with a `Children` source, APL places the generated menu inside that parent.

This plugin runs in NDMF's `Generating` phase, **before** APL, and simply re-parents the component so that condition is met. It doesn't depend on the shape of the generated output, so it's unlikely to break even if APL changes how it builds its menu.

## Limitations

- Only one catch-all target (one with an empty Target Libraries list) per avatar. With more than one, a warning is issued and the first in hierarchy order is used. Selective targets — those with libraries listed — are unlimited.
- A library claimed by no target, with no catch-all present, is left alone and appears at APL's default position. This is reported in the Console.
- The following two cases can't be resolved, so that particular library is skipped with a warning (other libraries are still processed):
  - the `Avatar Pose Library` is on the avatar root
  - the target is a descendant of that `Avatar Pose Library` (a parent-child cycle)
- Don't use this together with APL's own "Target" feature (a `VRCExpressionsMenu` asset reference). APL's source marks that feature as scheduled for removal, so this plugin doesn't build on it either.

## Requirements

- Unity 2022.3
- VRChat Avatars SDK 3.7+ / NDMF 1.14+ / Modular Avatar 1.10+
- AvatarPoseLibrary (HhotateA) — if it's not present, this plugin does nothing. **Verified against 1.2.42.**
  APL is not listed as a VPM dependency (so the package installs without it, and simply does nothing in that case), so version compatibility is documented here only and not enforced.

## License

MIT
