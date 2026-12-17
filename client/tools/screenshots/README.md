# Menu screenshots

Draws every menu screen in a copy of the project and saves one PNG each. Copy `ShotRunner.cs` to `Assets/Shots/` and `ShotsEntry.cs` to `Assets/Editor/` of a COPY of the project (not the real one), start a simulated-wallet server on port 5290 with a finished match `m1`, then run Unity without `-nographics`:

    Unity.exe -batchmode -projectPath <copy> -executeMethod ShotsEntry.Run

Set the `SHOT_DIR` environment variable to the output folder first.
