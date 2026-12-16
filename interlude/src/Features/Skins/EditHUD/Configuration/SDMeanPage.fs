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

    member this.SaveChanges() =
        Skins.save_hud_config { Content.HUD with SDMeanTextType = text_type.Value }

    override this.Content() =
        this.OnClose(this.SaveChanges)

        page_container()
            .With(
                PageSetting(
                    %"hud.sdmean.texttype",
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
                    .Pos(0)
                // PageSetting(%"hud.sdmean.showmean", Checkbox show_mean).Help(Help.Info("hud.sdmean.showmean")).Pos(0),
                // PageSetting(%"hud.sdmean.showsd", Checkbox show_sd).Help(Help.Info("hud.sdmean.showsd")).Pos(2)
            )

    override this.Title = %"hud.sdmean"
