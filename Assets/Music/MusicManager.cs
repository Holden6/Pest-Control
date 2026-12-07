using System.Net;
using UnityEngine;
using UnityEngine.Audio;

public class MusicManager : MonoBehaviour
{
    public Transform player;
    public RoomZone currentZone;
    public AudioSource atticTheme;
    public AudioSource basementTheme;
    public AudioSource roomsTheme;

    /*
    public AudioSource roomsThemeBand;
    public AudioSource roomsThemeDrums;
    private const float fadeDuration = 1f;
    private int chasingEnemies = 0;
    */

    // Update is called once per frame
    void Update()
    {
        RoomZone newZone = RoomZone.At(player.position);

        //if room change, change music
        if (newZone != null && newZone != currentZone)
        {
            if (newZone.roomName == "Attic")
            {
                stopAllTracks();
                atticTheme.Play();
            }

            else if(newZone.roomName == "Basement")
            {
                stopAllTracks();
                basementTheme.Play();
            }

            else if((newZone.roomName == "Living Room" || newZone.roomName == "Kitchen") && !(currentZone.roomName == "Living Room" || currentZone.roomName == "Kitchen"))
            {
                stopAllTracks();
                roomsTheme.Play();

                /*
                roomThemeBand.Play();
                roomsThemeDrums.volume = 0f;
                roomsThemeDrums.Play();
                */
            }

            currentZone = newZone;
        }

        /*
        //no adaptive elements for Attic/Basement
        if (newZone.roomName == "Attic" || newZone.roomName == "Basement")
        {
            return;
        }

        //adaptive music portion for LR/Kitchen
        float targetVolume = chasingEnemies > 0 ? 1f : 0f;

        roomsThemeDrums.volume = Mathf.Lerp(
            roomsThemeDrums.volume,
            targetVolume,
            Time.deltaTime * 3f
        );
        */
    }

    void stopAllTracks()
    {
        atticTheme.Stop();
        basementTheme.Stop();
        roomsTheme.Stop();

        /*
        roomsThemeBand.Stop();
        roomsThemeDrums.Stop();
        */
    }

    /*
    public void EnemyStartedChasing()
    {
        chasingEnemies++;
    }

    public void EnemyStoppedChasing()
    {
        chasingEnemies--;

        if(chasingEnemies < 0)
        {
            chasingEnemies = 0;
        }
    }
    */
}
