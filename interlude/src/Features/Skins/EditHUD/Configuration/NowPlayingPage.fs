namespace Interlude.Features.Skins.EditHUD

open Percyqaz.Common
open Percyqaz.Flux.UI
open Prelude
open Prelude.Skins.HudLayouts
open Prelude.State.Localisation
open Interlude
open Interlude.UI

type NowPlayingPage() =
    inherit Page()

    let config = Game.HUD

    let only_title = Setting.simple config.NowPlayingOnlyTitle
    let show_diff = Setting.simple config.NowPlayingShowDiff

    member this.SaveChanges() : unit =
        Game.Skins.SaveHUDConfig(
            { Game.HUD with
                NowPlayingOnlyTitle = only_title.Value
                NowPlayingShowDiff = show_diff.Value
            }
        )

    override this.Content() : Widget =
        this.OnClose(this.SaveChanges)

        page_container()
            .With(
                PageSetting(%"hud.now_playing.only_title", Checkbox only_title)
                    .Help(Help.Info("hud.now_playing.only_title"))
                    .Pos(0),
                PageSetting(%"hud.now_playing.show_diff", Checkbox show_diff)
                    .Help(Help.Info("hud.now_playing.show_diff"))
                    .Pos(2)
            )


    override this.Title = %"hud.now_playing"

