using LabApi.Events.CustomHandlers;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;

namespace SCP575;

public class SCP575 : Plugin<Config>
{
	public override string Name => "SCP-575";
	public override string Description => "Randomly causes blackouts and spawns SCP-575 throughout the round.";
	public override string Author { get; } = "OPGman";
    public override Version Version => new( 3, 0, 0 );
    public override Version RequiredApiVersion { get; } = new Version( LabApiProperties.CompiledVersion );

	public static SCP575 Instance = null!;
	public EventHandlers Events { get; } = new();

	public override void Enable()
	{
		Instance = this;
		CustomHandlersManager.RegisterEventsHandler( Events );
	}

	public override void Disable()
	{
		Instance = null!;
		CustomHandlersManager.UnregisterEventsHandler( Events );
	}
}
