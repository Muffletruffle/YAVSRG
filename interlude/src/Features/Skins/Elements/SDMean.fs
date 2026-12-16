namespace Interlude.Features.Play.HUD

open System
open Percyqaz.Flux.Graphics
open Percyqaz.Flux.UI
open Prelude
open Prelude.Gameplay.Scoring
open Prelude.Skins.HudLayouts
open Interlude.Content
open Interlude.Features.Play
open Interlude.Features.Gameplay

type SDMean(ctx: HudContext) =
    inherit StaticWidget(NodeType.None)

    let mutable cumul_sum = 0.0f
    let mutable cumul_square_sum = 0.0f
    let mutable mean = 0.0f
    let mutable sd = 0.0f
    let mutable note_count = 0

    let text_type = ctx.Config.SDMeanTextType

    let reset () =
        mean <- 0.0f
        sd <- 0.0f
        cumul_square_sum <- 0.0f
        cumul_sum <- 0.0f
        note_count <- 0

    let calc_mean_sd () =
        // formula: sqrt((cumul_square_sum / n) - mean^2)
        mean <- cumul_sum / (float32) note_count
        sd <- sqrt((cumul_square_sum / (max 1.0f (float32 note_count))) - (mean * mean))

    let sd_col (sd: float32) : Color * Color =
        Color.FromHsv(Math.Clamp((100.0f - 1.7f * MathF.Pow(MathF.Abs(sd), 1.16f)) / 255.0f, 0.0f, 1.0f), 1.0f, 1.0f),
        Colors.shadow_1

    let mean_col (mean: float32) : Color * Color =
        Color.FromHsv(Math.Clamp((100.0f - 16.5f * MathF.Pow(MathF.Abs(mean), 0.88f)) / 255.0f, 0.0f, 1.0f), 1.0f, 1.0f),
        Colors.shadow_1

    override this.Init(parent: Widget) =
        ctx.State.Subscribe(fun ev ->
            let x =
                match ev.Inner with
                | Hit e when not e.Missed ->
                    match e.Judgement with
                    | Some(j, _) -> ValueSome(j, e.Delta)
                    | None -> ValueNone
                | Hold e when not e.Missed ->
                    match e.Judgement with
                    | Some(j, _) -> ValueSome(j, e.Delta)
                    | None -> ValueNone
                | Release e when not e.Missed ->
                    match e.Judgement with
                    | Some(j, _) -> ValueSome(j, e.Delta)
                    | None -> ValueNone
                | _ -> ValueNone

            match x with
            | ValueSome(judge, delta) ->
                cumul_sum <- cumul_sum + (float32) delta
                cumul_square_sum <- cumul_square_sum + (float32 delta * float32 delta)
                note_count <- note_count + 1
                calc_mean_sd()
            | _ -> ()
        )
        |> ignore

        ctx.State.OnScoringChanged(fun () -> reset ()) |> ignore

        base.Init(parent)

    override this.Draw() =

        // sd = 0, mean = 1, sd+mean = 2

        let draw_one (left_str: string, value: float32, col: Color * Color, bound: Rect) =

            let right_bound = bound.SlicePercentR 0.73f

            Text.fill_b(Style.font, left_str, bound.SlicePercentL 0.25f, Colors.text, Alignment.LEFT)
            Text.fill_b(Style.font, sprintf "%.2f" value, right_bound.SlicePercentL 0.8f, col, Alignment.RIGHT)
            Text.fill_b(Style.font, "ms", (right_bound.SlicePercentR 0.2f).SlicePercentB 0.8f, col, Alignment.LEFT)

        match text_type with
        | SDMeanText.SD ->
            draw_one ("SD:", sd, sd_col(sd), this.Bounds)
        | SDMeanText.Mean ->
            draw_one ("M:", sd, mean_col(mean), this.Bounds)
        | SDMeanText.SD_Mean ->
            draw_one ("SD:", sd, sd_col(sd), this.Bounds.SlicePercentT 0.5f)
            draw_one ("M:", mean, mean_col(mean), this.Bounds.SlicePercentB 0.5f)
        | _ -> ()