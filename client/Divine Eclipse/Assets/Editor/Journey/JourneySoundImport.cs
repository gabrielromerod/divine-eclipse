using System;
using UnityEditor;
using UnityEngine;

namespace DivineEclipse.Tools
{
    sealed class JourneySoundImport:AssetPostprocessor
    {
        void OnPreprocessAudio()
        {
            if(!assetPath.StartsWith("Assets/Resources/Journey/Audio/",StringComparison.Ordinal))return;
            bool song=assetPath.Contains("/Score");
            var importer=(AudioImporter)assetImporter;
            importer.forceToMono=!song;
            var format=importer.defaultSampleSettings;
            format.loadType=song?AudioClipLoadType.Streaming:AudioClipLoadType.CompressedInMemory;
            format.compressionFormat=AudioCompressionFormat.Vorbis;
            format.quality=.72f;
            format.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
            importer.defaultSampleSettings=format;
        }
    }
}
