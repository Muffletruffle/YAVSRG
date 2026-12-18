namespace Interlude.Features.Play.HUD

open System
open Percyqaz.Flux.Graphics
open Percyqaz.Flux.Resources
open Percyqaz.Flux.UI
open Prelude
open Prelude.Gameplay.Scoring
open Prelude.Skins.HudLayouts
open Interlude
open Interlude.Content
open Interlude.Features.Play

type NowPlaying(ctx: HudContext) =
    inherit StaticWidget(NodeType.None)

    let metadata = ctx.State.Meta
    let diff = Calculator.Difficulty.calculate(ctx.State.Rate, ctx.State.WithColors.ToNoteData()).Overall

    let show_diff = ctx.Config.NowPlayingShowDiff

    override this.Init(parent: Widget) : unit =
        base.Init(parent)

    override this.Draw() : unit =
        let top_row = this.Bounds.SlicePercentT 0.5f

        let bottom_row = this.Bounds.SlicePercentB 0.5f
        let BL = bottom_row.SlicePercentL 0.65f
        let BR = bottom_row.SlicePercentR 0.30f

        let diff_name = if show_diff then sprintf " [%s]" metadata.DifficultyName else ""

        Text.fill_b(Style.font, sprintf "%s%s" metadata.Title diff_name, top_row, Colors.text, Alignment.LEFT)

        Text.fill_b(Style.font, sprintf "%s" metadata.Artist, BL, Colors.text_subheading, Alignment.LEFT)
        Text.fill_b(Style.font, sprintf "%s %.2f" FeatherIcons.STAR diff, BR, (Color.White, Calculator.Difficulty.color diff), Alignment.RIGHT)
