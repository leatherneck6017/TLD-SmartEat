# Changelog

## [1.0.0] - 09-Dec-26

- Settings are saved in `Mods/SmartEat/SmartEat.json`. An older `Mods/SmartEat.json` is moved there automatically.
- First release of Smart Eat: an EAT hotkey that picks the best food you're carrying and eats it.
- Optional preferred foods (USE PREFERRED FOODS, off by default) live in `Mods/SmartEat/PreferredFoods.txt`, one food per line with the top line eaten first. In-game names, gear names and partial names all work, so `cat tails` or `cooked meat` is enough. It starts with cooked meat, cured meat and cured fish, and it's reloaded whenever you change it.
- Skips drinks, energy drinks, raw meat and fish, and food below a minimum condition (20% by default).
- SKIP FOODS WITH BENEFITS (on by default) keeps first aid items and buff foods like pemmican and cooked recipes with buffs out of the pick. Plain warmth from hot food doesn't count as a benefit.
- SKIP TEA AND MEDICINE INGREDIENTS (on by default) holds back prepared plants you'd brew into tea or medicine, like prepared burdock, rose hips, reishi and birch bark. Everyday cooking ingredients and food in your preferred foods file are still eaten.
- SKIP INGREDIENTS FOR KNOWN RECIPES (off by default) saves the ingredients for recipe card recipes you've found, like cattail stalks and carrots for PORTER'S SOUP. Food in your preferred foods file is still eaten.
- Satchel food goes first, then your preferred foods, then opened cans and packages. The last tie is broken by worst calories per weight (the default), lowest condition, highest condition or fewest calories.
- Shows what it picked on screen, with its condition and calories and a SATCHEL or PREFERRED tag when that's why it won. You can turn this off with SHOW PICKED FOOD. Every pick is also written to the MelonLoader log.
- Plays the error sound and shows SMART EAT: NOTHING TO EAT when nothing qualifies, and stays quiet in menus, panels, text boxes and while you're already eating.
