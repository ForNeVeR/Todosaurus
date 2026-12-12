// SPDX-FileCopyrightText: 2026 Friedrich von Never <friedrich@fornever.me>
//
// SPDX-License-Identifier: MIT

module internal Todosaurus.Cli.Env

open System
open System.Threading
open TruePath

let private isCiOverride = AsyncLocal<bool option>()

let IsCi(): bool =
    match isCiOverride.Value with
    | Some v -> v
    | None ->
        let var = Environment.GetEnvironmentVariable"CI"
        not(isNull var) && var <> "0" && not (String.Equals(var, "false", StringComparison.InvariantCultureIgnoreCase))

/// <summary>Picks the directory that CI messages are relative to: <c>GITHUB_WORKSPACE</c> if it is set, the current
/// directory otherwise (other CI systems set <c>CI</c>, but not <c>GITHUB_WORKSPACE</c>).</summary>
let ResolveCiWorkspace(githubWorkspace: string | null, currentDirectory: AbsolutePath): AbsolutePath =
    match githubWorkspace with
    | null
    | "" -> currentDirectory
    | workspace -> AbsolutePath workspace

let CiWorkspace = lazy ResolveCiWorkspace(Environment.GetEnvironmentVariable "GITHUB_WORKSPACE", AbsolutePath.CurrentWorkingDirectory)

let SetIsCiOverride(value: bool option): unit =
    isCiOverride.Value <- value
