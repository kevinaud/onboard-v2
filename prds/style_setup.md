A Comprehensive Blueprint for Enforcing the Google C# Style Guide with ReSharper


I. Strategic Analysis: The Case for a Hybrid ReSharper Configuration

The request to enforce the Google C# Style Guide using JetBrains ReSharper CleanupCode within a modern.NET development stack (VS Code, Dev Containers, GitHub Actions) requires a nuanced, multi-layered configuration. A simple "drop-in" formatter or a default .editorconfig file is insufficient because the Google C# Style Guide contains rules that are incompatible with standard Roslyn-based formatters, including the user's current tool, CSharpier, and the built-in dotnet format command.
This report provides a complete implementation blueprint for a "hybrid configuration" that leverages both Roslyn (.editorconfig) and ReSharper (.DotSettings) configuration files. This architecture correctly allocates style rules to the appropriate engine, creating a system that is fast for local development and 100% accurate for CI enforcement.

1.1 The Central Conflict: Identifying the Google Style Guide's "Roslyn-Incompatible" Rules

The primary challenge stems from the fact that the Google C# Style Guide 1 specifies rules of two distinct types:
Roslyn-Compatible Rules: These are rules that map directly to standard .editorconfig properties. This category includes naming conventions (e.g., PascalCase for classes, _camelCase for private fields), modifier ordering, and formatting rules (e.g., K&R brace style).1
Proprietary-Level Rules: The guide also mandates a complex, multi-key class member ordering specification.1 Members must be grouped first by kind (e.g., nested types, then static fields, then instance fields, then constructors, then methods) and subsequently sub-sorted within each group by access modifier (Public, Internal, Protected internal, Protected, Private).
The root of the conflict lies in this second category. The.NET compiler platform (Roslyn) and the tooling built upon it, such as dotnet format 5, do not support this level of complex, multi-key member sorting. The .editorconfig file standard, which Roslyn consumes, has no vocabulary to express "sort by kind, then by access".6
This limitation is the explicit reason that opinionated formatters like CSharpier conflict with the guide and why dotnet format is an incomplete solution. The problem, as stated, cannot be solved using only .editorconfig.

1.2 The ReSharper CleanupCode Solution: Bridging the Capability Gap

The JetBrains ReSharper CleanupCode command-line tool 7 is the correct architectural choice because its analysis engine is not constrained by Roslyn's limitations. ReSharper possesses a proprietary "Type Members Layout" feature 8 that uses a detailed XML format to define exactly the kind of complex sorting patterns the Google guide requires.11
This capability enables the "hybrid configuration" architecture:
.editorconfig as the Primary Source of Truth: This file will define all Roslyn-compatible rules (naming, formatting, modifiers, using placement). It will be consumed by both the local VS Code environment for fast, "format-on-save" functionality and by the CleanupCode tool.
.sln.DotSettings as the Specialized Engine: This JetBrains-specific file 12 will contain only the proprietary settings that .editorconfig cannot handle—specifically, the complex Type Members Layout XML.
This hybrid approach works without conflict due to ReSharper's settings hierarchy. The ReSharper engine natively reads and respects .editorconfig files.13 Crucially, settings from an .editorconfig file always take precedence and override any conflicting settings found in .DotSettings files.13
This hierarchy prevents all conflicts. The 90% of the Google guide that maps to .editorconfig provides immediate feedback in VS Code. The remaining 10% (member layout) is defined in .DotSettings and is applied only by the CleanupCode tool, which serves as the ultimate arbiter of style in the CI pipeline. The result is a clean, non-conflicting, layered configuration that fully implements the Google C# Style Guide.

II. The Primary Source of Truth: Comprehensive.editorconfig for Google C# Style

This file is the foundation of the style guide implementation. It translates the Google C# Style Guide into Roslyn-compatible .editorconfig properties. This file should be placed in the root of the repository.

2.1 File Preamble and Global Settings

These settings establish baseline file hygiene and identify this file as the root configuration for the project.17

Code snippet


# This is the root.editorconfig file
root = true

[*]
end_of_line = lf
insert_final_newline = true
charset = utf-8

[*.{cs,vb}]
# C# and VB general settings
indent_style = space
indent_size = 4
tab_width = 4



2.2 Naming Conventions (Google-Compliant)

These rules enforce the Google C# Style Guide's naming conventions.1 This is achieved by defining three components: symbol groups (dotnet_naming_symbols), naming styles (dotnet_naming_style), and the naming rules (dotnet_naming_rule) that bind them together.4
This configuration precisely implements the following rules from the guide 1:
PascalCase for classes, methods, enums, public members, and namespaces.
camelCase for local variables and parameters.
_camelCase for private, protected, and internal fields and properties.
I prefix for interfaces.

Code snippet


# ==================================
# GOOGLE C# NAMING CONVENTIONS 
# ==================================

# 1. Define Symbol Groups (The 'What')
# ----------------------------------
dotnet_naming_symbols.public_symbols.applicable_kinds = class, struct, interface, enum, property, method, field, event, delegate, namespace
dotnet_naming_symbols.public_symbols.applicable_accessibilities = public
dotnet_naming_symbols.public_symbols.required_modifiers = 

dotnet_naming_symbols.internal_symbols.applicable_kinds = class, struct, interface, enum, property, method, field, event, delegate
dotnet_naming_symbols.internal_symbols.applicable_accessibilities = internal
dotnet_naming_symbols.internal_symbols.required_modifiers = 

dotnet_naming_symbols.private_symbols.applicable_kinds = class, struct, enum, property, method, field, event, delegate
dotnet_naming_symbols.private_symbols.applicable_accessibilities = private
dotnet_naming_symbols.private_symbols.required_modifiers = 

dotnet_naming_symbols.interface.applicable_kinds = interface
dotnet_naming_symbols.interface.applicable_accessibilities = public, internal, private, protected, protected_internal
dotnet_naming_symbols.interface.required_modifiers = 

dotnet_naming_symbols.non_public_fields_and_props.applicable_kinds = field, property
dotnet_naming_symbols.non_public_fields_and_props.applicable_accessibilities = private, internal, protected, protected_internal
dotnet_naming_symbols.non_public_fields_and_props.required_modifiers = 

dotnet_naming_symbols.parameters.applicable_kinds = parameter
dotnet_naming_symbols.parameters.applicable_accessibilities = 
dotnet_naming_symbols.parameters.required_modifiers = 

dotnet_naming_symbols.local_variables.applicable_kinds = local
dotnet_naming_symbols.local_variables.applicable_accessibilities = 
dotnet_naming_symbols.local_variables.required_modifiers = 

# 2. Define Naming Styles (The 'How')
# ---------------------------------
dotnet_naming_style.pascal_case_style.capitalization = pascal_case
dotnet_naming_style.pascal_case_style.required_prefix = 
dotnet_naming_style.pascal_case_style.required_suffix = 
dotnet_naming_style.pascal_case_style.word_separator = 
dotnet_naming_style.pascal_case_style.first_word_uppercase = true

dotnet_naming_style.camel_case_style.capitalization = camel_case
dotnet_naming_style.camel_case_style.required_prefix = 
dotnet_naming_style.camel_case_style.required_suffix = 
dotnet_naming_style.camel_case_style.word_separator = 
dotnet_naming_style.camel_case_style.first_word_uppercase = false

dotnet_naming_style.private_camel_case_style.capitalization = camel_case
dotnet_naming_style.private_camel_case_style.required_prefix = _
dotnet_naming_style.private_camel_case_style.required_suffix = 
dotnet_naming_style.private_camel_case_style.word_separator = 
dotnet_naming_style.private_camel_case_style.first_word_uppercase = false

dotnet_naming_style.interface_style.capitalization = pascal_case
dotnet_naming_style.interface_style.required_prefix = I
dotnet_naming_style.interface_style.required_suffix = 
dotnet_naming_style.interface_style.word_separator = 
dotnet_naming_style.interface_style.first_word_uppercase = true

# 3. Define Naming Rules (The 'Binding')
# ------------------------------------
dotnet_naming_rule.public_members_must_be_pascal_case.symbols = public_symbols
dotnet_naming_rule.public_members_must_be_pascal_case.style = pascal_case_style
dotnet_naming_rule.public_members_must_be_pascal_case.severity = warning

dotnet_naming_rule.internal_members_must_be_pascal_case.symbols = internal_symbols
dotnet_naming_rule.internal_members_must_be_pascal_case.style = pascal_case_style
dotnet_naming_rule.internal_members_must_be_pascal_case.severity = warning

dotnet_naming_rule.private_members_must_be_pascal_case.symbols = private_symbols
dotnet_naming_rule.private_members_must_be_pascal_case.style = pascal_case_style
dotnet_naming_rule.private_members_must_be_pascal_case.severity = warning

dotnet_naming_rule.interfaces_must_be_pascal_case_with_i_prefix.symbols = interface
dotnet_naming_rule.interfaces_must_be_pascal_case_with_i_prefix.style = interface_style
dotnet_naming_rule.interfaces_must_be_pascal_case_with_i_prefix.severity = warning

# This rule overrides the general private/internal rules for fields and properties [18, 19]
dotnet_naming_rule.non_public_fields_and_props_must_be_camel_case_with_underscore.symbols = non_public_fields_and_props
dotnet_naming_rule.non_public_fields_and_props_must_be_camel_case_with_underscore.style = private_camel_case_style
dotnet_naming_rule.non_public_fields_and_props_must_be_camel_case_with_underscore.severity = warning

dotnet_naming_rule.parameters_must_be_camel_case.symbols = parameters
dotnet_naming_rule.parameters_must_be_camel_case.style = camel_case_style
dotnet_naming_rule.parameters_must_be_camel_case.severity = warning

dotnet_naming_rule.local_variables_must_be_camel_case.symbols = local_variables
dotnet_naming_rule.local_variables_must_be_camel_case.style = camel_case_style
dotnet_naming_rule.local_variables_must_be_camel_case.severity = warning



2.3 Formatting and Whitespace Rules (K&R Style)

This section implements K&R (Kernighan & Ritchie) brace style, which is consistent with Google's Java and C++ style guides and is the implied (though not explicitly stated) style for C#. This is a primary source of conflict with other formatters.
The key setting, csharp_new_line_before_open_brace = none, places the opening brace on the same line as the declaration.3 The related else, catch, and finally settings are also set to false to keep them on the same line as the preceding closing brace, maintaining the K&R style.20

Code snippet


# ==================================
# GOOGLE C# FORMATTING (K&R STYLE)
# ==================================

# K&R Brace Style: Braces go on the SAME line 
csharp_new_line_before_open_brace = none

# K&R Control Flow: else/catch/finally go on the SAME line as the preceding '}' [20]
csharp_new_line_before_else = false
csharp_new_line_before_catch = false
csharp_new_line_before_finally = false

# Other New Line Preferences
csharp_new_line_before_members_in_object_initializers = true
csharp_new_line_before_members_in_anonymous_types = true
csharp_new_line_between_query_expression_clauses = true

# Space Preferences [23, 24]
csharp_space_after_cast = true
csharp_space_after_colon_in_inheritance_clause = true
csharp_space_after_comma = true
csharp_space_after_dot = false
csharp_space_after_keywords_in_control_flow_statements = true
csharp_space_after_semicolon_in_for_statement = true
csharp_space_around_binary_operators = before_and_after
csharp_space_around_declaration_statements = false
csharp_space_before_colon_in_inheritance_clause = true
csharp_space_before_comma = false
csharp_space_before_dot = false
csharp_space_before_open_square_brackets = false
csharp_space_before_semicolon_in_for_statement = false
csharp_space_between_empty_square_brackets = false
csharp_space_between_method_call_empty_parameter_list_parentheses = false
csharp_space_between_method_call_name_and_opening_parenthesis = false
csharp_space_between_method_call_parameter_list_parentheses = false
csharp_space_between_method_declaration_empty_parameter_list_parentheses = false
csharp_space_between_method_declaration_name_and_opening_parenthesis = false
csharp_space_between_method_declaration_parameter_list_parentheses = false
csharp_space_between_parentheses = false
csharp_space_between_square_brackets = false



2.4 Language and Organization Rules

This section configures language-level style preferences, most notably the exact modifier order and using directive organization specified in the Google guide.1

Modifier Order

The Google C# Style Guide provides an exact 15-token order for modifiers.1 This is translated directly into the csharp_preferred_modifier_order property.2

this. Qualification

The Google guide's examples do not use this. to qualify instance members, in contrast to other styles like StyleCop's SA1101.25 This qualification is explicitly disabled here to match the guide's cleaner aesthetic.

Code snippet


# ==================================
# GOOGLE C# LANGUAGE & ORGANIZATION
# ==================================

# 'using' directive organization 
# 'using' directives must be placed outside the namespace
csharp_using_directive_placement = outside_namespace:warning
# 'System' directives must be sorted first
dotnet_sort_system_directives_first = true:warning

# Modifier ordering [1, 2]
# This is the exact order specified by the Google C# Style Guide
csharp_preferred_modifier_order = public, protected, internal, private, new, abstract, virtual, override, sealed, static, readonly, extern, unsafe, volatile, async:warning

# 'this.' qualification (Disabled)
# Google style does not prefer 'this.' for instance members.
dotnet_style_qualification_for_field = false:suggestion
dotnet_style_qualification_for_property = false:suggestion
dotnet_style_qualification_for_method = false:suggestion
dotnet_style_qualification_for_event = false:suggestion

# Language preferences
dotnet_style_predefined_type_for_locals_parameters_members = true:warning
dotnet_style_predefined_type_for_member_access = true:warning
dotnet_style_var_for_built_in_types = true
dotnet_style_var_when_type_is_apparent = true
dotnet_style_var_elsewhere = true

# Expression-bodied members (prefer blocks for readability, per Google's examples)
csharp_style_expression_bodied_methods = false:suggestion
csharp_style_expression_bodied_constructors = false:suggestion
csharp_style_expression_bodied_operators = false:suggestion
csharp_style_expression_bodied_properties = true:suggestion
csharp_style_expression_bodied_indexers = true:suggestion
csharp_style_expression_bodied_accessors = true:suggestion
csharp_style_expression_bodied_lambdas = true:suggestion
csharp_style_expression_bodied_local_functions = false:suggestion

# Parentheses preferences
dotnet_style_parentheses_in_arithmetic_binary_operators = always_for_clarity:warning
dotnet_style_parentheses_in_relational_binary_operators = always_for_clarity:warning
dotnet_style_parentheses_in_other_binary_operators = always_for_clarity:warning
dotnet_style_parentheses_in_other_operators = never_if_unnecessary:suggestion

# Code-block preferences
csharp_prefer_braces = true:warning



III. The Proprietary Engine: ReSharper.DotSettings for Member Ordering

This section provides the second, critical configuration file. This file contains the ReSharper-proprietary settings that .editorconfig cannot handle—specifically, the complex Type Members Layout.

3.1 Creating the Team-Shared Settings File

This configuration must be stored in a "Team-Shared" settings file.12
Create a new file in the same directory as your .sln file.
Name this file to match your solution: .sln.DotSettings. For example, if your solution is MyProject.sln, this file must be MyProject.sln.DotSettings.
Add and commit this file to your source control repository.
The CleanupCode CLI will automatically discover and consume this file by convention.7 Alternatively, a path to a custom-named .DotSettings file can be provided to the CLI via the --settings argument.27

3.2 The Google C# Style "Type Members Layout" XML

Paste the following content exactly into your newly created .sln.DotSettings file. This XML blob defines the TYPE_MEMBERS_LAYOUT_PATTERN required by ReSharper.31
This pattern is a direct, faithful translation of the Google C# Style Guide's member ordering rules 1 into the ReSharper XML schema.11

XML


<wpf:ResourceDictionary xml:space="preserve" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" xmlns:s="clr-namespace:System;assembly=mscorlib" xmlns:ss="urn:shemas-jetbrains-com:settings-storage-xaml" xmlns:wpf="http://schemas.microsoft.com/winfx/2006/xaml/presentation">
  <s:String x:Key="/Default/CodeStyle/CodeFormatting/CSharpFormat/TYPE_MEMBERS_LAYOUT_PATTERN">
    <Pattern>
      <!-- 
      This pattern enforces the Google C# Style Guide member ordering 
      1. Nested types (classes, enums, delegates, events)
      2. Static, const, and readonly fields
      3. Fields and properties (Instance)
      4. Constructors and finalizers
      5. Methods
      
      Each group is sub-sorted by access modifier:
      Public, Internal, Protected internal, Protected, Private
      -->

      <!-- 1. Nested classes, enums, delegates and events. -->
      <Entry>
        <Match>
          <Or>
            <Kind Is="class"/>
            <Kind Is="struct"/>
            <Kind Is="interface"/>
            <Kind Is="enum"/>
            <Kind Is="delegate"/>
            <Kind Is="event"/>
          </Or>
        </Match>
        <Sort>
          <Access Order="public internal protected-internal protected private"/>
        </Sort>
      </Entry>
      
      <!-- 2. Static, const and readonly fields. -->
      <Entry>
        <Match>
          <And>
            <Kind Is="field"/>
            <Or>
              <Static/>
              <Kind Is="constant"/>
              <Readonly/>
            </Or>
          </And>
        </Match>
        <Sort>
          <Access Order="public internal protected-internal protected private"/>
        </Sort>
      </Entry>

      <!-- 3. Fields and properties (Instance). -->
      <Entry>
        <Match>
          <And>
            <Or>
              <Kind Is="field"/>
              <Kind Is="property"/>
            </Or>
            <Not>
              <Or>
                <Static/>
                <Kind Is="constant"/>
                <Readonly/>
              </Or>
            </Not>
          </And>
        </Match>
        <Sort>
          <Access Order="public internal protected-internal protected private"/>
        </Sort>
      </Entry>

      <!-- 4. Constructors and finalizers. -->
      <Entry>
        <Match>
          <Or>
            <Kind Is="constructor"/>
            <Kind Is="destructor"/>
          </Or>
        </Match>
        <Sort>
          <Static/>
          <Access Order="public internal protected-internal protected private"/>
        </Sort>
      </Entry>
      
      <!-- 5. Methods. -->
      <Entry>
        <Match>
          <Kind Is="method"/>
        </Match>
        <Sort>
          <Access Order="public internal protected-internal protected private"/>
        </Sort>
      </Entry>
      
      <!-- All other members -->
      <Entry>
        <Match>
          <Kind Is="member"/>
        </Match>
        <Sort>
          <Access Order="public internal protected-internal protected private"/>
        </Sort>
      </Entry>

    </Pattern>
  </s:String>
</wpf:ResourceDictionary>


To clarify the translation, the following table maps the Google Style Guide rules directly to the ReSharper XML schema elements used in the pattern above.

Google Style Guide Rule
ReSharper XML Schema
1. Nested classes, enums, delegates and events.
<Kind Is="class"/>, <Kind Is="enum"/>, <Kind Is="delegate"/>, <Kind Is="event"/> (also struct and interface)
2. Static, const and readonly fields.
<And>, <Kind Is="field"/>, <Or>, <Static/>, <Kind Is="constant"/>, <Readonly/>
3. Fields and properties.
<Or>, <Kind Is="field"/>, <Kind Is="property"/> (with a <Not> clause to exclude static/const/readonly)
4. Constructors and finalizers.
<Or>, <Kind Is="constructor"/>, <Kind Is="destructor"/>
5. Methods.
<Kind Is="method"/>
Sub-sort: Public, Internal, Protected internal, Protected, Private.
<Sort><Access Order="public internal protected-internal protected private"/></Sort>


3.3 Advanced Optimization: Creating a Custom Cleanup Profile

By default, CleanupCode runs the "Full Cleanup" profile 7, which is inefficient as it re-processes all the rules already defined in .editorconfig. A significant performance optimization is to define a custom profile that only runs the tasks that Roslyn cannot, namely "Apply file layout."
This step requires a ReSharper license (or a trial) to be installed in Visual Studio one time to generate the profile.32
With ReSharper installed, open ReSharper > Options > Code Editing > Code Cleanup.
Click "Add" to create a new profile. Name it GoogleStyle.
In the profile settings, uncheck all boxes.
Check only the box for "Reformat code" and "Apply file layout".
Click "Save To" and select "Solution '' team-shared".
This action will add the custom profile definition to your .sln.DotSettings file.30 The free CleanupCode CLI can now be instructed to use this optimized profile in the CI pipeline via the --profile="GoogleStyle" argument 27, resulting in a much faster and more targeted style check.
If this step is performed, the .sln.DotSettings file will be appended with an additional key similar to this:

XML


<s:String x:Key="/Default/CodeStyle/CodeCleanup/Profiles/=GoogleStyle/@EntryIndexedValue">
  <?xml version="1.0" encoding="utf-16"?>
  <Profile name="GoogleStyle">
    <ReformatCode>True</ReformatCode>
    <ApplyFileLayout>True</ApplyFileLayout>
  </Profile>
</s:String>



IV. Development Lifecycle Integration Blueprint

This final section provides the concrete implementation details for integrating the hybrid configuration (.editorconfig and .DotSettings) into the specified development stack.

4.1 Core Tooling Setup (Dev Containers & Local Environment)

The CleanupCode tool is distributed as a.NET tool via the JetBrains.ReSharper.GlobalTools NuGet package.36 The best practice is to install this as a repository-local tool, which versions the tool's version alongside the source code, ensuring all developers and the CI pipeline use the exact same version.
At the root of the solution, run the following commands:
Create the tool manifest (if one does not already exist). This creates a .config/dotnet-tools.json file.28
Bash
dotnet new tool-manifest


Install the CleanupCode tool and add it to the manifest. NOTE: It is critical to use the --prerelease flag when installing because our project uses .net 9 and the current non-pre-release version of ReSharper.GlobalTools is not yet compatible with .net 9.
Bash
dotnet tool install JetBrains.ReSharper.GlobalTools --prerelease


Commit the resulting .config/dotnet-tools.json file to source control.

devcontainer.json Configuration

To ensure this tool is automatically installed inside the Dev Container, add a postCreateCommand to the devcontainer.json file. This command will run after the container is built and restore all tools listed in the manifest.39
Add this to your .devcontainer/devcontainer.json:

JSON


{
  "name": "Your Project",
  "image": "mcr.microsoft.com/devcontainers/dotnet:8.0",
  //... other container settings...

  // Run 'dotnet tool restore' after the container is created
  "postCreateCommand": "dotnet tool restore",

  //... other customizations...
  "customizations": {
    "vscode": {
      "extensions": [
        "ms-dotnettools.csdevkit",
        "editorconfig.editorconfig"
      ]
    }
  }
}



4.2 VS Code Developer Experience (The "90% Solution")

The VS Code environment, equipped with the C# Dev Kit 41, uses the Roslyn language service for formatting.43 This setup will provide a fast, "90% accurate" local formatting experience.
When a file is saved, VS Code will apply all rules from the .editorconfig file (K&R braces, naming, modifier order). It will not apply the complex member ordering from the .DotSettings file. This is an intentional and beneficial feature of the hybrid architecture, as it provides instant, lightweight formatting locally, while deferring the slower, more complex sorting to the CI pipeline.
Add this to your workspace .vscode/settings.json file:

JSON


{
  // Enable format-on-save [44]
  "editor.formatOnSave": true,

  // Ensure C# Dev Kit is the default formatter for [csharp] files 
  "[csharp]": {
    "editor.defaultFormatter": "ms-dotnettools.csdevkit"
  }
}



4.3 Continuous Integration Enforcement (The "100% Gatekeeper")

This is the final and most important step. The GitHub Actions workflow serves as the ultimate gatekeeper, running the full jb cleanupcode command, which respects both the .editorconfig and .sln.DotSettings files.
Instead of an "auto-fix" action that commits changes 45, this workflow uses a "verify-no-changes" approach. It runs CleanupCode and then uses git diff to check if any files were modified.7 If a diff is detected, it means a developer committed non-compliant code, and the git diff --exit-code command will return a non-zero exit code, failing the build.46
Create the following file: .github/workflows/style-check.yml

YAML


name: Check Code Style

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main, develop ]

jobs:
  style-check:
    runs-on: ubuntu-latest

    steps:
    - name: Checkout repository
      uses: actions/checkout@v4

    - name: Setup.NET SDK
      uses: actions/setup-dotnet@v4
      with:
        # Use the same.NET version as your project
        dotnet-version: '8.0.x' 

    - name: Restore.NET local tools
      run: dotnet tool restore
      # This installs the 'jb' CLI from.config/dotnet-tools.json

    - name: Build the solution
      run: dotnet build --no-restore
      # CRITICAL: CleanupCode requires a built solution
      # to correctly analyze all code and references.

    - name: Run ReSharper CleanupCode
      run: jb cleanupcode YourSolution.sln --profile="GoogleStyle"
      # This command automatically finds and uses both:
      # 1..editorconfig (for naming, formatting)
      # 2. YourSolution.sln.DotSettings (for member layout)
      # It uses the optimized "GoogleStyle" profile.[27, 35]
      # If not using a custom profile, omit the --profile argument
      # to use the default "Full Cleanup".

    - name: Check for formatting changes
      run: |
        # This is the "verify" step.
        # If 'jb cleanupcode' made any changes, 'git diff'
        # will detect them and exit with a non-zero code,
        # which fails the workflow step.[7, 46]
        git diff --exit-code
        echo "::notice::Code style is compliant."


This workflow completes the solution by establishing an automated, non-negotiable check that guarantees all code merged into the main branches fully adheres to the Google C# Style Guide, as defined by the hybrid configuration.
Works cited
C# at Google Style Guide | styleguide, accessed November 1, 2025, https://google.github.io/styleguide/csharp-style.html
IDE0036: Order modifiers - .NET | Microsoft Learn, accessed November 1, 2025, https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/style-rules/ide0036
how to change the brace pattern {} in visual studio code, for the C# language, accessed November 1, 2025, https://stackoverflow.com/questions/78219154/how-to-change-the-brace-pattern-in-visual-studio-code-for-the-c-sharp-langua
Code-style naming rules - .NET | Microsoft Learn, accessed November 1, 2025, https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/style-rules/naming-rules
dotnet format command - .NET CLI - Microsoft Learn, accessed November 1, 2025, https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-format
Is there way to define required class members order in the .editorconfig file?, accessed November 1, 2025, https://stackoverflow.com/questions/66316300/is-there-way-to-define-required-class-members-order-in-the-editorconfig-file
CleanupCode Command-Line Tool | ReSharper Documentation - JetBrains, accessed November 1, 2025, https://www.jetbrains.com/help/resharper/CleanupCode.html
Rearrange members with file and type layout patterns | ReSharper - JetBrains, accessed November 1, 2025, https://www.jetbrains.com/help/resharper/File_and_Type_Layout.html
Resharper Clean-up Code - how to affect sorting of methods? - Stack Overflow, accessed November 1, 2025, https://stackoverflow.com/questions/1509244/resharper-clean-up-code-how-to-affect-sorting-of-methods
How to reorder type members with Resharper? - Stack Overflow, accessed November 1, 2025, https://stackoverflow.com/questions/1440131/how-to-reorder-type-members-with-resharper
In-depth look at Customizing Type Layout with ReSharper – Hadi ..., accessed November 1, 2025, https://hadihariri.com/2011/01/04/in-depth-look-at-customizing-type-layout-with-resharper/
How to set team-wide ReSharper and code formatting settings? - Stack Overflow, accessed November 1, 2025, https://stackoverflow.com/questions/18781322/how-to-set-team-wide-resharper-and-code-formatting-settings
Use EditorConfig | ReSharper Documentation - JetBrains, accessed November 1, 2025, https://www.jetbrains.com/help/resharper/Using_EditorConfig.html
Code Formatting - ReSharper Essentials - YouTube, accessed November 1, 2025, https://www.youtube.com/watch?v=QpeTw4p3aeU
Use EditorConfig | ReSharper for Visual Studio Code Documentation - JetBrains, accessed November 1, 2025, https://www.jetbrains.com/help/resharper-vscode/Using_EditorConfig.html
Manage and share ReSharper settings - JetBrains, accessed November 1, 2025, https://www.jetbrains.com/help/resharper/Sharing_Configuration_Options.html
EditorConfig, accessed November 1, 2025, https://editorconfig.org/
VS Code C# braces NOT on new lines [duplicate] - Stack Overflow, accessed November 1, 2025, https://stackoverflow.com/questions/74595091/vs-code-c-sharp-braces-not-on-new-lines
Format C# braces on the same line in VS Code - Stack Overflow, accessed November 1, 2025, https://stackoverflow.com/questions/49136015/format-c-sharp-braces-on-the-same-line-in-vs-code
C# formatting options - .NET | Microsoft Learn, accessed November 1, 2025, https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/style-rules/csharp-formatting-options
How to enable alternative StyleCop rules (prefixed with SX) when using StyleCopAnalyzers (Roslyn)? - Stack Overflow, accessed November 1, 2025, https://stackoverflow.com/questions/44438840/how-to-enable-alternative-stylecop-rules-prefixed-with-sx-when-using-stylecopa
The dotnet format command and StyleCop.Analyzers - DEV Community, accessed November 1, 2025, https://dev.to/fujieda/the-dotnet-format-command-and-stylecopanalyzers-4m5i
Code Cleanup with the ReSharper Command Line Tools - The JetBrains Blog, accessed November 1, 2025, https://blog.jetbrains.com/dotnet/2018/03/01/code-cleanup-resharper-command-line-tools/
Getting started with Resharper Global Tools | by Alexander Hagerman - Medium, accessed November 1, 2025, https://medium.com/@n0mn0m/getting-started-with-resharper-global-tools-70dc40a88ef2
InspectCode Command-Line Tool | ReSharper Documentation - JetBrains, accessed November 1, 2025, https://www.jetbrains.com/help/resharper/InspectCode.html
How can I apply a custom .DotSettings-file without any defaults using the ReSharper CLI?, accessed November 1, 2025, https://www.reddit.com/r/Jetbrains/comments/18kgdg9/how_can_i_apply_a_custom_dotsettingsfile_without/
File Layout | ReSharper Documentation - JetBrains, accessed November 1, 2025, https://www.jetbrains.com/help/resharper/Reference__Options__Languages__CSharp__Type_Members_Layout.html
Improving Your Team's Productivity Through Consistent Code Style - PostSharp Blog, accessed November 1, 2025, https://blog.postsharp.net/code-style
How can I edit the ReSharper code cleanup profile without a license? - Stack Overflow, accessed November 1, 2025, https://stackoverflow.com/questions/71696270/how-can-i-edit-the-resharper-code-cleanup-profile-without-a-license
How to run ReSharper CLI with only rules specified in .DotSettings file? - Stack Overflow, accessed November 1, 2025, https://stackoverflow.com/questions/77674373/how-to-run-resharper-cli-with-only-rules-specified-in-dotsettings-file
ArturWincenciak/ReSharper_CleanupCode_Demo: Usage a GitHub Action that allows you to run ReSharper's CleanupCode Command-Line Tool in order to automatically apply code style rules and reformat code in a project, accessed November 1, 2025, https://github.com/ArturWincenciak/ReSharper_CleanupCode_Demo
ReSharper command line tools, accessed November 1, 2025, https://www.jetbrains.com/help/resharper/ReSharper_Command_Line_Tools.html
JetBrains.ReSharper.GlobalTools 2025.2.4 - NuGet, accessed November 1, 2025, https://www.nuget.org/packages/jetbrains.resharper.globaltools
JetBrains.ReSharper.GlobalTools 2025.3.0-eap03 - NuGet, accessed November 1, 2025, https://www.nuget.org/packages/JetBrains.ReSharper.GlobalTools/2025.3.0-eap03
Dev Containers in Visual Studio Code - Aspire - Microsoft Learn, accessed November 1, 2025, https://learn.microsoft.com/en-us/dotnet/aspire/get-started/dev-containers
Exploring new .NET releases with Dev Containers - Microsoft Developer Blogs, accessed November 1, 2025, https://devblogs.microsoft.com/dotnet/dotnet-in-dev-container/
C# Dev Kit FAQ - Visual Studio Code, accessed November 1, 2025, https://code.visualstudio.com/docs/csharp/cs-dev-kit-faq
Visual Studio Code for C# : r/csharp - Reddit, accessed November 1, 2025, https://www.reddit.com/r/csharp/comments/17rfo2h/visual_studio_code_for_c/
Formatting and Linting - Visual Studio Code, accessed November 1, 2025, https://code.visualstudio.com/docs/csharp/formatting-linting
Actions · GitHub Marketplace - ReSharper CLI CleanupCode, accessed November 1, 2025, https://github.com/marketplace/actions/resharper-cli-cleanupcode
How to run git diff in github actions - Stack Overflow, accessed November 1, 2025, https://stackoverflow.com/questions/65944700/how-to-run-git-diff-in-github-actions
