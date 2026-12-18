namespace Interlude.Features.Skins.EditHUD

open Percyqaz.Common
open Percyqaz.Flux.UI
open Prelude.Skins.HudLayouts
open Prelude
open Interlude.Content
open Interlude.UI

type SDMeanPage() =
    inherit Page()

    let config = Content.HUD

    let text_type = Setting.simple config.SDMeanTextType
    let show_gradients = Setting.simple config.SDMeanGradients

    member this.SaveChanges() =
        Skins.save_hud_config
            { Content.HUD with SDMeanTextType = text_type.Value; SDMeanGradients = show_gradients.Value }

    override this.Content() =
        this.OnClose(this.SaveChanges)

        page_container()
            .With(
                PageSetting(
                    %"hud.sdmean.textformat",
                    SelectDropdown(
                        [|
                            SDMeanText.SD_Mean, %"hud.sdmean.sd_mean"
                            SDMeanText.SD, %"hud.sdmean.sd"
                            SDMeanText.Mean, %"hud.sdmean.mean"
                        |],
                        text_type
                    )
                )
                    .Help(Help.Info("hud.sdmean.textformat"))
                    .Pos(0),
                PageSetting(%"hud.sdmean.gradients", Checkbox show_gradients)
                    .Help(Help.Info("hud.sdmean.gradients"))
                    .Pos(2)
            )

    override this.Title = %"hud.sdmean"
