# Smart Eat

[![Total Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-SmartEat/total.svg?label=total%20downloads)](https://github.com/leatherneck6017/TLD-SmartEat/releases)
[![Latest Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-SmartEat/latest/total.svg?label=latest%20downloads)](https://github.com/leatherneck6017/TLD-SmartEat/releases/latest)

<img width="960" height="540" alt="Smart Eat" src="imgs/SmartEat-thumbnail.jpg" />

Smart Eat adds an EAT hotkey that picks something sensible from your pack and eats it, so you don't have to dig through the FOOD AND DRINK tab or the RADIAL. It skips drinks, raw meat, food that's about to make you sick, and food you'd rather save for its benefits. If you turn on preferred foods, it goes for those first, and finishes opened cans before starting new ones. It also tells you what it picked. If nothing qualifies, you'll hear the usual error sound and see SMART EAT: NOTHING TO EAT.

## Features

- One key to eat. It uses the game's normal eating path, so it's the same as clicking the item in your inventory.
- Optional preferred foods, listed in a text file you can add anything to. The file starts with cooked meat, then cured meat, then cured fish.
- Drinks, energy drinks, raw meat and fish, and low-condition food are skipped. So are first aid items and food with buffs, like pemmican and cooked recipes with buffs, so you don't waste them on a plain meal. Prepared plants you'd brew into tea or medicine, like prepared burdock, are held back too.
- Satchel food goes first, like it does on the radial, so you can always force a pick by putting it in your satchel (PINNED TO RADIAL).
- Opened cans and packages get finished first.
- When everything else is tied, it picks by lowest condition, highest condition, fewest calories, or worst calories per weight.
- A short message shows what it picked, like SMART EAT: COOKED VENISON (78%, 562 CAL) - PREFERRED #1. The tag at the end says SATCHEL or PREFERRED # plus the line it matched in your list when that's why the item came out on top, and it's left off otherwise. Every pick also goes to the MelonLoader log.
- It only works during gameplay. It won't fire in menus, the inventory or other panels, while you're typing in a text box, while you're placing an item, or while you're already eating.

## Settings

Open OPTIONS > MOD SETTINGS > SMART EAT.

![Smart Eat in MOD SETTINGS](imgs/SmartEatSettings.jpg)

**HOTKEY**
- **EAT KEY** (default unbound): the key that eats. Pick one that isn't already in use.
- **SHOW PICKED FOOD** (default on): shows the picked food's name, condition and calories on screen, or SMART EAT: NOTHING TO EAT when there's nothing to pick. The MelonLoader log gets a line either way.

**PREFERRED FOODS**
- **USE PREFERRED FOODS** (default off): when on, food listed in your preferred foods file is picked before anything else. When off, everything's ranked the same. See [Preferred Foods File](#preferred-foods-file) below.

**FILTERS**
- **SKIP DRINKS** (default on): leaves coffee, tea, soda and other drinks alone. Energy drinks are always skipped, same as vanilla's radial.
- **SKIP RAW MEAT AND FISH** (default on): leaves raw meat, raw fish and uncooked dishes alone.
- **SKIP FOODS WITH BENEFITS** (default on): leaves alone anything on the FIRST AID tab or that treats an affliction. It also skips food with a buff when you eat it: rest, fatigue or condition-over-time effects, and the recipe buffs the game shows as benefit arrows on a dish, like max condition, max stamina, carry weight, cabin fever or insomnia resistance. Pemmican is always caught. Plain warmth from hot food and the calories themselves don't count. If another mod moves items onto the FIRST AID tab, they get skipped too.
- **SKIP TEA AND MEDICINE INGREDIENTS** (default on): leaves prepared plants alone so you can brew them, like PREPARED BURDOCK, PREPARED ROSE HIPS, PREPARED REISHI and PREPARED BIRCH BARK. They don't do much eaten on their own. The benefit comes from the tea. It catches any food that cooks into a drink or a first aid item, so modded teas count too, and those four by name in case their tea is set up some other way. Ordinary cooking ingredients like carrots, cans and cattails are still eaten, and so is anything in your preferred foods file.
- **SKIP INGREDIENTS FOR KNOWN RECIPES** (default off): leaves alone food that a recipe card recipe you've found asks for. Once you know PORTER'S SOUP, for example, your cattail stalks and carrots are saved for it. Only recipe card recipes count, since every basic recipe is known from the start and would protect almost everything. Raw meat and fish follow SKIP RAW MEAT AND FISH, and food in your preferred foods file is still eaten. The list updates as soon as you find another card.
- **MINIMUM CONDITION (%)** (default 20, range 0–100): food below this is never picked. Vanilla's higher food poisoning risk starts below 20%. Ruined food only counts if it's in your satchel and this is set to 0, which matches how the radial treats it.

**ORDERING**
- **SATCHEL FIRST** (default on): satchel food is picked before anything else.
- **OPENED ITEMS FIRST** (default on): opened cans and packages come before unopened ones.
- **PICK ORDER** (default WORST CALORIES PER WEIGHT): breaks the last tie. LOWEST CONDITION eats what'll spoil soonest, HIGHEST CONDITION eats your best food, FEWEST CALORIES eats the smallest item, and WORST CALORIES PER WEIGHT eats the heaviest food for what it gives you, which lightens your pack fastest.

The rules apply in this order: filters, satchel, preferred foods, opened, then pick order.

### Preferred Foods File

Your preferred foods live in `Mods/SmartEat/PreferredFoods.txt`. It's created the first time you start the game with Smart Eat, and it explains itself at the top. The short version:

- One food per line. The top line is eaten first, then the next, and anything not in the file comes after all of them.
- Use the name you see in game, like Cured Meat, or the gear name, like `GEAR_CuredMeat`.
- Partial names are fine. `cooked meat` matches every cooked meat, `cat tails` matches CAT TAIL STALK and `pemmican` matches PEMMICAN BAR. Case, spaces and a plural s don't matter.
- A full gear name starting with `GEAR_` only matches that exact item.
- Foods that match the same line count as equally preferred, so the other rules (opened first, then pick order) choose between them.
- Put a `#` in front of a line to turn it off.
- Changes apply the next time you press the EAT KEY, no restart needed. Delete the file to get the default list back.

Here's an example that eats cattails first, then any cooked meat, then cured meat, and treats one particular fish as a last resort:

```
# eat these first
cat tails
cooked meat
cured meat
GEAR_CookedLakeWhiteFish
```

The default file has COOKED MEAT, CURED MEAT and CURED FISH, with the cooked fish and BEEF JERKY listed below them behind a `#` so you can turn them on.

Food in the file is still eaten when SKIP TEA AND MEDICINE INGREDIENTS or SKIP INGREDIENTS FOR KNOWN RECIPES would hold it back. The other filters still apply, so to eat pemmican with the key you'd also turn off SKIP FOODS WITH BENEFITS.

Settings are saved in `Mods/SmartEat/SmartEat.json`. If you still have an older `Mods/SmartEat.json`, it's moved there automatically.

### ExtraHotkeysReborn

Smart Eat works fine next to ExtraHotkeysReborn. Just leave that mod's EAT FOOD key unbound, or give the two mods different keys, so one key press doesn't eat twice.

## Requirements

- The Long Dark (tested on v2.61)
- MelonLoader v0.7.2
- [ModSettings](https://github.com/DigitalzombieTLD/ModSettings)

## Installation

<details><summary>Instructions</summary>

1. Download the latest release and extract it.
2. Copy the `SmartEat` folder into your game's `Mods` folder (for example, `E:\SteamLibrary\steamapps\common\TheLongDark\Mods`), so it looks like this:

   ```
   TheLongDark
   └── Mods
       └── SmartEat
           ├── SmartEat.dll
           └── manifest.json
   ```

   MelonLoader only loads a mod in a subfolder when `manifest.json` is next to the DLL, so keep both files together.
3. Make sure ModSettings is installed too.
4. Launch the game and set your EAT KEY under OPTIONS > MOD SETTINGS > SMART EAT.

</details>

## Credits

- Hinterland Studio for creating this amazing game
- Other TLD modders for inspiration and reference materials
- zorgesho and pineapple54 for ExtraHotkeys and ExtraHotkeysReborn, which got me thinking about a smarter Eat key
- The TLD Modding Discord server for guidance, testing, and feedback
- Modding Framework and Libraries: MelonLoader, Harmony (HarmonyLib), Il2CppInterop, and ModSettings

## Building from Source

<details><summary>Instructions</summary>

1. Clone or open the project in Visual Studio / .NET SDK targeting `net6.0`.
2. Update `TLDPath` in `src/SmartEat/SmartEat.csproj` to point to your The Long Dark installation directory (currently set to `E:\SteamLibrary\steamapps\common\TheLongDark`).
3. Build the project so references from `$(TLDPath)\MelonLoader\net6\*.dll`, `$(TLDPath)\MelonLoader\Il2CppAssemblies\*.dll` and `$(TLDPath)\Mods\ModSettings.dll` resolve.
4. On a successful build, `BuildActions.targets` copies `SmartEat.dll` and `manifest.json` into `Mods\SmartEat\` automatically.

</details>

## Issues

If you encounter any, please report them on the [GitHub Issues](https://github.com/leatherneck6017/TLD-SmartEat/issues) page or contact me directly on the [TLD Modding Discord](https://discord.gg/tldmodding) (@leatherneck6017).

## AI Disclaimer

AI tools were consulted during the development of this mod as part of my learning process for exploring The Long Dark's IL2CPP APIs and troubleshooting. All code was tested and verified in-game.

## License

This project is open source and available under the [MIT License](LICENSE.txt).
