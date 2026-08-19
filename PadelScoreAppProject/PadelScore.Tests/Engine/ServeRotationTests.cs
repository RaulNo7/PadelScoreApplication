using FluentAssertions;
using PadelScore.Engine;
using PadelScore.Models;

namespace PadelScore.Tests.Engine;

public class ServeRotationTests
{
    private readonly PlayerInfo _carlos = new("Carlos");
    private readonly PlayerInfo _maria = new("Maria");
    private readonly PlayerInfo _juan = new("Juan");
    private readonly PlayerInfo _pedro = new("Pedro");
    private TeamInfo TeamA => new(_carlos, _maria);
    private TeamInfo TeamB => new(_juan, _pedro);

    // Test 1: Initial serve matches setup
    [Fact]
    public void InitializeServe_SetsCorrectServer()
    {
        var serve = ServeRotationService.InitializeServe(Team.A, _carlos, TeamA, TeamB);

        serve.ServingTeam.Should().Be(Team.A);
        serve.ServingPlayer.Name.Should().Be("Carlos");
    }

    // Test 2: Serve switches after game
    [Fact]
    public void RotateServe_SwitchesTeam()
    {
        var serve = ServeRotationService.InitializeServe(Team.A, _carlos, TeamA, TeamB);
        var rotated = ServeRotationService.RotateServe(serve, TeamA, TeamB, false, false);

        rotated.ServingTeam.Should().Be(Team.B);
    }

    // Test 3: Alternates within team
    [Fact]
    public void RotateServe_AlternatesPlayersWithinTeam()
    {
        var serve = ServeRotationService.InitializeServe(Team.A, _carlos, TeamA, TeamB);

        // Game 1: Carlos serves, then rotate
        var g2 = ServeRotationService.RotateServe(serve, TeamA, TeamB, false, false);
        g2.ServingTeam.Should().Be(Team.B);
        g2.ServingPlayer.Name.Should().Be("Juan");

        // Game 3: back to Team A, should be Maria
        var g3 = ServeRotationService.RotateServe(g2, TeamA, TeamB, false, false);
        g3.ServingTeam.Should().Be(Team.A);
        g3.ServingPlayer.Name.Should().Be("Maria");

        // Game 5: back to Team A, should be Carlos again
        var g4 = ServeRotationService.RotateServe(g3, TeamA, TeamB, false, false);
        var g5 = ServeRotationService.RotateServe(g4, TeamA, TeamB, false, false);
        g5.ServingTeam.Should().Be(Team.A);
        g5.ServingPlayer.Name.Should().Be("Carlos");
    }

    // Test 6: New set rotation - receiving team serves
    [Fact]
    public void RotateServe_NewSet_ReceivingTeamServes()
    {
        var serve = ServeRotationService.InitializeServe(Team.A, _carlos, TeamA, TeamB);
        var newSet = ServeRotationService.RotateServe(serve, TeamA, TeamB, isNewSet: true, false);

        newSet.ServingTeam.Should().Be(Team.B);
    }

    // Test 7: Manual override works
    [Fact]
    public void OverrideServer_ChangesServer()
    {
        var serve = ServeRotationService.InitializeServe(Team.A, _carlos, TeamA, TeamB);
        var overridden = ServeRotationService.OverrideServer(serve, Team.B, _pedro, TeamA, TeamB);

        overridden.ServingTeam.Should().Be(Team.B);
        overridden.ServingPlayer.Name.Should().Be("Pedro");
        overridden.IsManualOverride.Should().BeTrue();
    }

    // Test 8: Auto-rotation resumes after override
    [Fact]
    public void RotateServe_AfterOverride_ResumesNormalRotation()
    {
        var serve = ServeRotationService.InitializeServe(Team.A, _carlos, TeamA, TeamB);
        var overridden = ServeRotationService.OverrideServer(serve, Team.B, _pedro, TeamA, TeamB);
        var next = ServeRotationService.RotateServe(overridden, TeamA, TeamB, false, false);

        next.IsManualOverride.Should().BeFalse();
    }

    // Test 10: Player names display correctly
    [Fact]
    public void GetServerDisplay_ShowsPlayerName()
    {
        var serve = ServeRotationService.InitializeServe(Team.A, _carlos, TeamA, TeamB);
        var display = ScoringEngine.GetServerDisplay(serve);

        display.Should().Contain("Carlos");
        display.Should().Contain("Team A");
    }
}
