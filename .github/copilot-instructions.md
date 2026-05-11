# GitHub Copilot Instructions for ExGT UrbanCombat (Continued)

## Mod Overview and Purpose
ExGT UrbanCombat (Continued) is a continuation and update of the original mod by 小面包 that introduces a range of specialized equipment, buildings, and weapons tailored for urban warfare scenarios. The mod enhances the RimWorld experience by adding new strategic elements and tools for urban combat engagements.

## Key Features and Systems

1. **Stable Stock**: A bidirectional stabilizing gun stock that helps inexperienced shooters improve shooting accuracy.

2. **Hemostatic Station**: A medical facility with an automated injection system providing hemostatic drugs to nearby allies.

3. **Mobile Barricade**: Mechanoid-deployed, bulletproof barricade that explodes when destroyed.

4. **Demolition Bomb**: A sticky bomb launcher crafted for urban demolition purposes.

5. **Turret Belt**: A portable machine-gun turret launcher deployable anywhere on the battlefield.

6. **Bulletproof Equipment**: Essential urban combat gear including shields and helmets.

7. **Experimental Salvo Rifle**: A historical styled rifle capable of firing five bullets at once to improve hit probability. Unlocked by researching Microelectronics Basics.

8. **KS23K and KS23KMA**: Variants of a semi-automatic horror shotgun, with KS23KMA featuring magnetic tracks and capable of launching demolition bombs.

9. **Carbine**: A short-barrel rifle ideal for close-quarters combat in narrow cityscapes.

## Coding Patterns and Conventions

- **Namespace and Class Naming**: Follow C# conventions for naming namespaces and classes. Use PascalCase for both with meaningful and descriptive names.

- **Method Naming**: Employ PascalCase for public methods and camelCase for private methods, focusing on clarity and brevity.

- **File Structure**: Maintain an organized project structure. Each class is typically defined in its own file named after the class (e.g., `Comp_HemostaticStation.cs`).

- **Comments and Documentation**: Document methods and classes with XML comments where necessary to clarify complex logic or usage.

## XML Integration
The mod employs XML for defining in-game objects, items, and their properties. XML files should be used to define:

- Item definitions and properties.
- Crafting recipes and attributes.
- Research prerequisites and unlocks.

Maintain consistent tag usage and correct file indentation for readability.

## Harmony Patching
Harmony is employed for altering existing game code without directly modifying the base code. Use Harmony for intercepting game behavior and apply selective changes:

- **Patch Classes**: Create patch classes for methods that need interception.
- **Attributes**: Use Harmony attributes (e.g., `HarmonyPatch`, `Prefix`, `Postfix`) to designate methods for patching.
- **Descriptive Logging**: Include logging within Harmony patches for easier debugging and understanding of runtime changes.

## Suggestions for Copilot

1. **Complex Logic Handling**: Utilize Copilot to generate boilerplate code for complex patches or frequently invoked methods (e.g., projectile launch behavior).

2. **Documentation Generation**: Leverage Copilot to create XML comments for newly added methods to ensure consistent documentation.

3. **Pattern Application**: Suggest consistent coding patterns for naming, structure, and method signatures to ensure codebase uniformity.

4. **Harmony Patch Creation**: Use Copilot for generating initial Harmony patch templates when modifying existing game behavior.

5. **Code Refactoring**: Aid in refactoring repetitive code blocks, especially in common method implementations or XML loading routines. 

By adhering to these guidelines, developers can ensure the continuation and enhancement of the ExGT UrbanCombat mod for an improved user experience tailored to urban combat scenarios in RimWorld.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.
