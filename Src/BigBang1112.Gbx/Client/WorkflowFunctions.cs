using BigBang1112.Gbx.Client.Attributes;
using GBX.NET.Engines.Game;
using GbxToolAPI;
using TmEssentials;

namespace BigBang1112.Gbx.Client;

public static class WorkflowFunctions
{
    [ButtonName("Extract ghosts")]
    public static IEnumerable<NodeFile<CGameCtnGhost>> ExtractGhosts(CGameCtnReplayRecord replay)
    {
        return replay.GetGhosts().Select(x => new NodeFile<CGameCtnGhost>(x, Formatter.FormatAsFileName(x), GameVersion.IsManiaPlanet(x)));
    }
    
    [ButtonName("Extract ghosts")]
    public static IEnumerable<NodeFile<CGameCtnGhost>> ExtractGhosts(CGameCtnMediaClip clip)
    {
        return clip.GetGhosts().Select(x => new NodeFile<CGameCtnGhost>(x, Formatter.FormatAsFileName(x), GameVersion.IsManiaPlanet(x)));
    }

    [ButtonName("Extract map object")]
    public static NodeFile<CGameCtnChallenge> ExtractMapObject(CGameCtnReplayRecord replay)
    {
        if (replay.Challenge is null)
        {
            throw new InvalidOperationException("Map is not available in the replay.");
        }

        return new NodeFile<CGameCtnChallenge>(replay.Challenge, Formatter.FormatAsFileName(replay.Challenge), GameVersion.IsManiaPlanet(replay.Challenge));
    }

    [ButtonName("Extract map binary")]
    public static byte[] ExtractMapBinary(CGameCtnReplayRecord replay)
    {
        return replay.ChallengeGbxData?.Data ?? throw new InvalidOperationException("Map is not available in the replay.");
    }

    [ButtonName("Extract embedded data")]
    public static BinFile? ExtractEmbeddedData(CGameCtnChallenge map)
    {
        if (map.EmbeddedZipData is not { Length: > 0 } data)
        {
            return null;
        }

        return new(Data: data, FileName: $"{TextFormatter.Deformat(map.MapName)}-embed.zip");
    }

    [ButtonName("Extract ghosts")]
    public static IEnumerable<NodeFile<CGameCtnGhost>> ExtractGhosts(CGameCtnChallenge map)
    {
        if (map.ClipIntro is not null)
        {
            foreach (var ghost in ExtractGhosts(map.ClipIntro))
            {
                yield return ghost;
            }
        }

        if (map.ClipGroupInGame is not null)
        {
            foreach (var ghost in map.ClipGroupInGame.Clips.SelectMany(x => ExtractGhosts(x.Clip)))
            {
                yield return ghost;
            }
        }

        if (map.ClipGroupEndRace is not null)
        {
            foreach (var ghost in map.ClipGroupEndRace.Clips.SelectMany(x => ExtractGhosts(x.Clip)))
            {
                yield return ghost;
            }
        }

        if (map.ClipAmbiance is not null)
        {
            foreach (var ghost in ExtractGhosts(map.ClipAmbiance))
            {
                yield return ghost;
            }
        }
    }
}
