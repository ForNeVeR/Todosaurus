// SPDX-FileCopyrightText: 2026 Friedrich von Never <friedrich@fornever.me>
//
// SPDX-License-Identifier: MIT

module Todosaurus.Tests.EnvTests

open TruePath
open Xunit

open Todosaurus.Cli

[<Fact>]
let ``CI workspace is GITHUB_WORKSPACE when it is set``(): unit =
    let cwd = AbsolutePath.CurrentWorkingDirectory / "cwd"
    let workspace = AbsolutePath.CurrentWorkingDirectory / "workspace"
    Assert.Equal(workspace, Env.ResolveCiWorkspace(workspace.Value, cwd))

[<Fact>]
let ``CI workspace is the current directory when GITHUB_WORKSPACE is not set``(): unit =
    let cwd = AbsolutePath.CurrentWorkingDirectory / "cwd"
    Assert.Equal(cwd, Env.ResolveCiWorkspace(null, cwd))

[<Fact>]
let ``CI workspace is the current directory when GITHUB_WORKSPACE is empty``(): unit =
    let cwd = AbsolutePath.CurrentWorkingDirectory / "cwd"
    Assert.Equal(cwd, Env.ResolveCiWorkspace("", cwd))
