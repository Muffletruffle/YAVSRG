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

    let show_diff = Setting.simple config.NowPlayingShowDiff

    member this.SaveChanges() : unit =
        Game.Skins.SaveHUDConfig(
            { Game.HUD with
                NowPlayingShowDiff = show_diff.Value
            }
        )

    override this.Content() : Widget =
        this.OnClose(this.SaveChanges)

        page_container()
            .With(
                PageSetting(%"hud.now_playing.show_diff", Checkbox show_diff)
                    .Help(Help.Info("hud.now_playing.show_diff"))
                    .Pos(0)
            )


    override this.Title = %"hud.now_playing"

