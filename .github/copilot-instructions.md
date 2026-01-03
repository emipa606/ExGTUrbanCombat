# GitHub Copilot Instructions for ExGT UrbanCombat (Continued) Mod

## Mod Overview and Purpose
The ExGT UrbanCombat (Continued) mod is an updated version of a mod initially developed by 小面包. This mod focuses on enhancing urban combat experiences within RimWorld by adding a variety of specialized equipment, structures, and weapons designed for tactical engagements in urban environments.

## Key Features and Systems
- **Stable Stock**: A bidirectional gun stock that assists inexperienced shooters in maintaining accuracy.
- **Hemostatic Station**: An automated medical station that administers hemostatic drugs to nearby friendly units.
- **Mobile Barricade**: A deployable bulletproof barricade that explodes upon destruction.
- **Demolition Bomb**: A sticky bomb launcher used for urban demolition activities.
- **Turret Belt**: Portable machine gun turret that can be deployed for defense.
- **Bulletproof Equipment**: Includes bulletproof shield and helmet for improved protection.
- **Experimental Salvo Rifle**: A rifle capable of firing multiple bullets simultaneously to increase hit probability; unlockable through Microelectronics Basics.
- **KS23K**: A semi-automatic shotgun with a barrel akin to an auto cannon.
- **Carbine**: A short-barrel rifle optimized for close-quarters and street combat.

## Coding Patterns and Conventions
- **Naming Conventions**: Use PascalCase for classes and methods. Private methods and variables typically begin with a lowercase letter.
- **Class Design**: Utilize composition over inheritance where practical. Most features are implemented as `ThingComp` or `CompProperties` classes.
- **Code Separation**: Separate logical units into individual classes for better maintainability and clarity.

## XML Integration
- XML is used extensively for defining the objects and properties in the mod. Integrate C# components with XML definitions for seamless interactions between game assets and logic.
- Use XML to define things like `ThingDef`, `HediffDef`, and `RecipeDef` in combination with the C# classes listed above.

## Harmony Patching
- Implement Harmony patches for advanced modifications to the base game's behavior without directly altering the core game code.
- Ensure patches are robust and check for null references to avoid causing unexpected behaviors when the base game updates.

## Suggestions for Copilot
- **Autocompletion**: Utilize Copilot for boilerplate code such as class definitions, property accessors, and typical method signatures.
- **Pattern Recognition**: Leverage Copilot's pattern recognition to quickly adapt existing methods or classes when adding similar new features.
- **Error Checking**: Use Copilot to insert common error checking snippets, particularly when dealing with Harmony patches.
- **Refactoring**: When modifying or refactoring existing code, use Copilot to support clean-up tasks such as renaming variables or methods consistently.
- **Documentation**: Utilize Copilot to generate and maintain documentation comments for methods and classes, ensuring they remain up-to-date with the codebase.
- **Testing**: Assist with generating test cases or fake data based on existing method signatures for validation during development.

This document serves as a guide for contributors and users of GitHub Copilot within the context of the ExGT UrbanCombat (Continued) mod development, providing insights into the mod's purpose, features, and coding conventions to enhance collaboration and implementation.
