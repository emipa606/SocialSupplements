# GitHub Copilot Instructions for Social Supplements (Continued) Mod

## Mod Overview and Purpose

The Social Supplements (Continued) mod is an update to pelador's original Social Supplements mod. It adds social items and mood-altering effects for use in the RimWorld game. This mod is dependent on the Medical Supplements mod to function correctly.

## Key Features and Systems

### Social Items
- New social items are introduced, which can be used by colonists to alter their mood and behavior.
- These items include various types of "hot" foods and beverages, such as Cayenne pepper powder, spicy meals, and vaping products.

### Mood Alteration
- The mod includes mood alterations associated with the new social items.
- These mood alterations are designed to fit within the vanilla theme of RimWorld while still allowing for refinement.

### Research Projects and Bulk Recipes
- Research projects are provided for the new social items.
- Bulk recipes for vanilla drugs such as Pekoe tea, flake, yayo, go-juice, wake-up, and smokeleaf joints have been added.

### Mod Options
- The mod includes an option to vary the base research costs by a percentage level.

## Coding Patterns and Conventions

### C# Files
- The mod uses Harmony patches to modify vanilla RimWorld behavior.
- The C# files are organized into several classes, each responsible for a specific aspect of the mod's functionality.
- Key classes include:
  - `CompProperties_SSVapeUses`: Contains properties for vaping items.
  - `HarmonySetup`: Sets up Harmony patches.
  - `JoyGiver_Ingest_CanIngestForJoy`: Modifies the joy-giving behavior of ingestible items.
  - `CompUseEffect_SSVape`: Handles the effects of using vaping items.
  - `SSHediffEffecter`: Manages hediff effects for social items.

### XML Files
- The mod's XML files define the new social items, research projects, and recipes.
- These XML files are organized into several categories, including food and drink, chilli-based items, and drugs.
- Key XML files include:
  - `Defs_Chilli.xml`: Defines chilli-based items and recipes.
  - `Defs_PowderedMilk.xml`: Defines powdered milk and related recipes.
  - `Defs_SSDrugs_Base.xml`: Defines the base category for social drugs.
  - `Defs_PowerBar.xml`: Defines items and recipes related to power bars.

## XML Integration

- XML files are used to define new items, recipes, and research projects.
- Each XML file contains several `<Def>` elements, each representing a different aspect of the mod's functionality.
- For example, `Defs_Chilli.xml` includes `<harvestedThingDef>`, `<hediffDef>`, `<RecipeDef>`, and `<ThingDef>` elements.

## Harmony Patching

- Harmony patches are used to modify vanilla RimWorld behavior.
- The `HarmonySetup.cs` file sets up the Harmony patches.
- Each patch is defined as a method in a class, and the method is annotated with `[HarmonyPatch]` attributes.
- For example, the `JoyGiver_Ingest_CanIngestForJoy` class includes a `Postfix` method that modifies the joy-giving behavior of ingestible items.

## Suggestions for Copilot

### General Tips
- When working with XML files, ensure that each `<Def>` element has the correct attributes and values.
- When working with Harmony patches, ensure that the patch methods are correctly annotated and that the vanilla behavior is being modified as intended.

### Specific Examples
- To add a new social item, create a new XML file with the appropriate `<Def>` elements and define the item's properties.
- To modify the behavior of a vanilla item, create a new Harmony patch in the `HarmonySetup.cs` file and annotate the patch method with the appropriate attributes.

By following these guidelines, you should be able to effectively use GitHub Copilot to develop and maintain the Social Supplements (Continued) mod for RimWorld.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

