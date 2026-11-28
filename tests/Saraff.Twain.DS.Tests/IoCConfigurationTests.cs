using System;
using System.ComponentModel;
using Saraff.IoC;
using Xunit;
using TwainIoC = Saraff.Twain.DS.IoC;

[assembly: TwainIoC.BindService(typeof(Saraff.Twain.DS.Tests.IGreeting), typeof(Saraff.Twain.DS.Tests.Greeting))]

namespace Saraff.Twain.DS.Tests {

    public interface IGreeting {
        string Greet();
    }

    public sealed class Greeting : Component, IGreeting {
        public string Greet() => "hi";
    }

    public sealed class Consumer {

        public IGreeting Greeting {
            get;
            private set;
        }

        [TwainIoC.ServiceRequired]
        public Consumer(IGreeting greeting) {
            this.Greeting=greeting;
        }
    }

    public sealed class PropertyConsumer : Component {

        [TwainIoC.ServiceRequired]
        public IGreeting Greeting {
            get;
            set;
        }
    }

    /// <summary>
    /// Verifies that the Saraff.IoC 2.x configuration groups exposed through
    /// <c>Saraff.Twain.DS.IoC._Configuration</c> are actually applied to the container.
    /// A regression here would silently break dependency injection of capabilities/sources.
    /// </summary>
    public sealed class IoCConfigurationTests {

        private static IConfiguration CreateConfiguration() {
            var _configurationType=typeof(TwainIoC.ServiceRequiredAttribute).Assembly.GetType("Saraff.Twain.DS.IoC._Configuration", true);
            return (IConfiguration)Activator.CreateInstance(_configurationType, true);
        }

        [Fact]
        public void ConstructorInjectionAndBindServiceAreApplied() {
            using(var _container=new ServiceContainer(IoCConfigurationTests.CreateConfiguration())) {
                _container.Load(typeof(Consumer).Assembly);
                var _consumer=_container.CreateInstance<Consumer>();

                Assert.NotNull(_consumer.Greeting);
                Assert.Equal("hi", _consumer.Greeting.Greet());
            }
        }

        [Fact]
        public void PropertyInjectionIsApplied() {
            using(var _container=new ServiceContainer(IoCConfigurationTests.CreateConfiguration())) {
                _container.Load(typeof(PropertyConsumer).Assembly);
                var _consumer=_container.CreateInstance<PropertyConsumer>();

                Assert.NotNull(_consumer.Greeting);
                Assert.Equal("hi", _consumer.Greeting.Greet());
            }
        }
    }
}

