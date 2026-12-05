// SPDX-FileCopyrightText: 2026 Friedrich von Never <friedrich@fornever.me>
//
// SPDX-License-Identifier: MIT

module Todosaurus.Tests.EnvTests

open System
open TruePath
open Xunit

open Todosaurus.Cli

[<Fact>]
let ``CI workspace is GITHUB_WORKSPACE when it is set``(): unit =
    let cwd = IO.Path.GetFullPath "cwd"
    let workspace = IO.Path.GetFullPath "workspace"
    Assert.Equal(AbsolutePath workspace, Env.ResolveCiWorkspace(workspace, cwd))

[<Fact>]
let ``CI workspace is the current directory when GITHUB_WORKSPACE is not set``(): unit =
    let cwd = IO.Path.GetFullPath "cwd"
    Assert.Equal(AbsolutePath cwd, Env.ResolveCiWorkspace(null, cwd))

[<Fact>]
let ``CI workspace is the current directory when GITHUB_WORKSPACE is empty``(): unit =
    let cwd = IO.Path.GetFullPath "cwd"
    Assert.Equal(AbsolutePath cwd, Env.ResolveCiWorkspace("", cwd))
