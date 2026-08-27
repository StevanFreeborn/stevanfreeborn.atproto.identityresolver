namespace StevanFreeborn.Atproto.IdentityResolver.Tests;

public class GreeterTests
{
  [Fact]
  public void SayHello_WhenCalled_ItShouldReturnHi()
  {
    Greeter.SayHello().Should().Be("Hi!");
  }
}