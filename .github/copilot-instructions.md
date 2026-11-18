# GitHub Copilot Instructions for ExGT UrbanCombat (Continued)

## Mod Overview and Purpose
ExGT UrbanCombat (Continued) is an update to the existing mod developed by 小面包. This mod enhances the urban combat experience in RimWorld by introducing various specialized equipment, buildings, and weapons. It aims to provide players with a more dynamic and immersive urban warfare scenario.

## Key Features and Systems
### Special Equipment
- **Stable Stock**: A bidirectional stable gun stock that aids inexperienced shooters.
- **Bulletproof Equipment**: Includes shields and helmets to provide protection.
- **Experimental Salvo Rifle**: A high-accuracy weapon that can fire multiple rounds simultaneously.

### Buildings
- **Hemostatic Station**: Automatically provides hemostatic drugs to injured troops.
- **Mobile Barricade**: A bulletproof barricade that explodes upon destruction.

### Weapons
- **Demolition Bomb**: A sticky bomb launcher for urban demolition.
- **Turret Belt**: A portable machine gun tower that can be thrown out for deployment.
- **KS23K and KS23KMA**: Semi-automatic versions of the horror shotgun with an auto-cannon barrel.
- **Carbine**: A short-barrel rifle used in close quarters combat.

## Coding Patterns and Conventions
The ExGT UrbanCombat (Continued) mod follows standard RimWorld modding conventions. Key practices include:

- **Mod Structure**: The mod is organized with a clear directory structure for C# source files and XML definition files.
- **Class Naming**: C# classes are named descriptively, such as `Comp_BarricadeExplosion_CE` and `Comp_BulletproofShield`.
- **Method Naming**: Methods follow a camelCase naming convention, and are named to clearly describe their functionality, e.g., `CompDrawWornExtras` and `Draw_BulletproofShield`.
- **Comments and Documentation**: Code is well-documented with comments explaining complex logic and purpose of methods.
- **Error Handling**: Robust error handling is implemented to manage potential exceptions and unexpected behavior.

## XML Integration
ExGT UrbanCombat (Continued) integrates with RimWorld's XML definition system to add new items, equipment, and buildings. Key XML files include:

- **Apparel**: Defines new apparel items like bulletproof shields and helmets.
- **DamageDef**: Custom damage definitions for specialized weapons and effects.
- **Items**: New item definitions for specialized equipment and weapons.
- **RecipeDefs**: Recipes for producing new items and equipment.

### Example XML Snippet
xml
<ThingDef Name="BulletproofShield" ParentName="Apparel_Shield" abstract="false">
  <label>Bulletproof Shield</label>
  <description>A shield made of advanced materials providing excellent protection.</description>
  <defName>BulletproofShield</defName>
  <graphicData>
    <texPath>Things/Apparel/BulletproofShield</texPath>
  </graphicData>
  <statBases>
    <statDef>ArmorRating</statDef>
    <value>12</value>
  </statBases>
  <category>Apparel</category>
  <apparel>
    <warmth>0.5</warmth>
    <insulationSocialProximity>0.2</insulationSocialProximity>
  </apparel>
</ThingDef>


## Harmony Patching
The mod uses Harmony patching to extend or modify existing RimWorld functionality. Key Harmony patches include:

- **Comp_BarricadeExplosion_CE**: Extends the functionality of the mobile barricade to include an explosion effect upon destruction.
- **Comp_BulletproofShield**: Adds visual and functional enhancements to the bulletproof shield worn by colonists.
- **Comp_MicroTurretExplosion**: Enhances the turret belt to include an explosion effect when destroyed.

### Example Harmony Patch
csharp
public static class HarmonyPatches
{
    [HarmonyPatch(typeof(ThingWithComps), "PostPostApplyDamage")]
    public static class PostPostApplyDamagePatch
    {
        [HarmonyPostfix]
        public static void PostPostApplyDamage(ThingWithComps __instance, ref DamageInfo dinfo)
        {
            if (__instance.TryGetComp<Comp_BarricadeExplosion_CE>() != null)
            {
                // Custom explosion logic
            }
        }
    }
}


## Suggestions for Copilot
To facilitate effective assistance from Copilot in the ExGT UrbanCombat (Continued) mod, consider the following guidelines:

1. **Contextualize Requests**: When requesting Copilot's assistance, provide detailed context about the specific feature or system you are working on. This will help Copilot generate more relevant and accurate code snippets.
2. **Code Snippets**: Use Copilot to generate code snippets for new classes, methods, or XML definitions. Ensure that the generated code adheres to the mod's coding conventions.
3. **Debugging**: Utilize Copilot to generate debugging code, such as logging statements or exception handling blocks, to help identify and fix issues in the mod.
4. **Documentation**: Use Copilot to generate documentation comments for new or modified classes and methods. This will improve the mod's maintainability and readability.
5. **Testing**: Use Copilot to generate test cases for new features or bug fixes. This will help ensure that the mod remains stable and functional.

By following these guidelines, you can leverage Copilot's capabilities to enhance the ExGT UrbanCombat (Continued) mod more efficiently and effectively.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

