# GitHub Copilot Instructions for ELIFSRTSHelicopters (Continued)

## Mod Overview and Purpose

**Mod Name:** [ELIF] SRTS - Helicopters (Continued)

**Description:** 
Ever wanted to fly through RimWorld with style and practicality? Well, helicopters are here to bring you just that, helicopters have always been the king when it comes to aeronautical utility, the ability for helicopters to land without a runway is incredibly useful, especially when secure spaces are of a premium due to pesky raiders trying to steal your tables, it also allows you to launch attack operations without needing an entire airfield to land on, which is great for retaliation and retaking your stolen tables.

## Key Features and Systems

- **Helicopter Types:** The mod includes 4 specialized helicopters for various use cases: strategic bombing, fast deploy extra-long-range transport, a huge capacity but slow transport, and a fuel-hungry huge capacity fast transport.
- **Propellers:** Each helicopter has its own unique propeller that ramps up during takeoff and ramps down after landing, and the rotors don't spin when not fueled.
- **Dust Effects:** Visual effects for dust and dirt are emitted whenever the rotors are spinning.
- **Compatibility:** Works well with SRTS and other related mods like AIRDOCK. Partial compatibility issues with Combat Extended.

## Coding Patterns and Conventions

- **C# Files:** 
  - `CompProps_Rotor.cs`: Contains properties for the rotor component.
  - `RotorComponent.cs`: Handles the logic for the rotor component.
  - `RotorDef.cs`: Defines rotor properties.

- **XML Integration:**
  - The mod defines various helicopter types in XML files, such as `ELIF_AH-1ZAttack_SkyFaller.xml` and `ELIF_AW109Transport_SkyFaller.xml`.

- **Harmony Patching:**
  - The mod uses Harmony patches to integrate with the base game and other mods. This includes patches for transport jobs and bombing operations.

## XML Integration

- **Def Files:** The mod uses XML def files to define various helicopter types, including their properties and behaviors.
- **Structure:** Each helicopter type has its own XML file that specifies its attributes, such as fuel capacity, bomb capacity, and rotor properties.

## Harmony Patching

- **Purpose:** To integrate the mod with the base game and other mods, Harmony patches are used to modify existing game functions.
- **Usage:** Ensure that Harmony is correctly referenced and that patches are applied correctly to avoid conflicts.

## Suggestions for Copilot

- **Useful Snippets:**
  - **C# Component Snippets:** Common patterns for creating components that interact with the game's mechanics.
  - **XML Def Snippets:** Templates for defining new items, buildings, and vehicles.
  - **Harmony Patch Snippets:** Examples of how to create and apply Harmony patches.

- **Coding Standards:**
  - Follow the RimWorld coding standards and conventions.
  - Ensure that code is maintainable and well-documented.

- **Testing and Validation:**
  - Validate that patches do not conflict with other mods.
  - Test new features thoroughly in game to ensure they work as expected.

By following these guidelines and utilizing Copilot effectively, you can contribute to the development of the ELIFSRTSHelicopters mod and enhance the gaming experience for RimWorld players.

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
- Use SonarQubeMCP to query SonarQube issues and quality gates for this project before addressing SonarQube findings.
- Use RimworldMCP to inspect RimWorld logs, exceptions, loaded mods, and game definitions when relevant.
- Use ModIssuesMCP's `get_mod_issues` tool to retrieve this mod's Trello issues when requested. Pass the absolute mod root containing `About\About.xml` as `mod_path`, not the `Source` folder; if unsure, ask the user. Check the freshness metadata; cached issues may not be current.
- MCP tools may require enabling or approval in Visual Studio. Report unavailable tools or errors rather than guessing results.

