using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.Scp079Events;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Wrappers;
using MEC;
using static SCP575.SCP575;

namespace SCP575;

public class EventHandlers : CustomEventsHandler
{
	private bool BlackoutActive = false;

	public IEnumerator<float> BlackoutLoop()
	{
		while ( true )
		{
			float delay = UnityEngine.Random.Range( Instance.Config.MinDelay, Instance.Config.MaxDelay );
			yield return Timing.WaitForSeconds( delay );
			if ( UnityEngine.Random.Range( 0, 101 ) < Instance.Config.BlackoutChance )
			{
				float duration = UnityEngine.Random.Range( Instance.Config.MinDuration, Instance.Config.MaxDuration );
				Announcer.Message( Instance.Config.BlackoutStartSound, playBackground: false, priority: 100 );
				Map.TurnOffLights( duration );
				BlackoutActive = true;
				Timing.RunCoroutine( AttackLoop(), "575Attack" );
				yield return Timing.WaitForSeconds( duration );
				Timing.KillCoroutines( "575Attack" );
				Announcer.Message( Instance.Config.BlackoutEndSound, playBackground: false, priority: 100 );
				BlackoutActive = false;
			}
		}
	}

	public IEnumerator<float> AttackLoop()
	{
		yield return Timing.WaitForSeconds( 5f );
		while ( true )
		{
			foreach ( Player ply in Player.List )
			{
				bool hasWorkingFlashlight = ( ply.CurrentItem is FirearmItem gun && gun.FlashlightEnabled ) || ( ply.CurrentItem is FlashlightItem flashlight && flashlight.IsEmitting );
				if ( ply.Room?.GetClosestLightController( ply )?.LightsEnabled is false && ply.IsHuman && !hasWorkingFlashlight )
					ply.Damage( Instance.Config.Damage, "SCP-575" );
				yield return Timing.WaitForSeconds( 5f );
			}
		}
	}

	public override void OnServerRoundStarted()
	{
		Timing.RunCoroutine( BlackoutLoop(), "575Blackout" );
	}

	public override void OnServerWaitingForPlayers()
	{
		Timing.KillCoroutines( "575Blackout" );
		BlackoutActive = false;
	}

	public override void OnPlayerTriggeringTesla( PlayerTriggeringTeslaEventArgs ev )
	{
		if ( BlackoutActive && Instance.Config.DisableTeslas )
			ev.IsAllowed = false;
	}

	public override void OnScp079GainingExperience( Scp079GainingExperienceEventArgs ev )
	{
		if ( BlackoutActive && Instance.Config.DisableExperience )
			ev.IsAllowed = false;
	}
}
