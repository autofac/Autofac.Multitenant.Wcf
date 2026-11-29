// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.ServiceModel;
using System.ServiceModel.Dispatcher;
using Autofac.Multitenant.Wcf.Test.Stubs;
using Xunit;

namespace Autofac.Multitenant.Wcf.Test;

public class TenantPropagationBehaviorTests
{
    [Fact]
    public void AddBindingParameters_EndpointOverload()
    {
        var behavior = new TenantPropagationBehavior<string>(new StubTenantIdentificationStrategy());

        var exception = Record.Exception(() => behavior.AddBindingParameters(null!, null!));
        Assert.Null(exception);
    }

    [Fact]
    public void AddBindingParameters_ServiceOverload()
    {
        var behavior = new TenantPropagationBehavior<string>(new StubTenantIdentificationStrategy());

        var exception = Record.Exception(() => behavior.AddBindingParameters(null!, null!, null!, null!));
        Assert.Null(exception);
    }

    [Fact]
    public void ApplyClientBehavior_NullClientRuntime()
    {
        var behavior = new TenantPropagationBehavior<string>(new StubTenantIdentificationStrategy());
        var ex = Assert.Throws<ArgumentNullException>(() => behavior.ApplyClientBehavior(null!, null!));
        Assert.Equal("clientRuntime", ex.ParamName);
    }

    [Fact]
    public void ApplyDispatchBehavior_EndpointOverload()
    {
        var behavior = new TenantPropagationBehavior<string>(new StubTenantIdentificationStrategy());

        var exception = Record.Exception(() => behavior.ApplyDispatchBehavior(null!, (EndpointDispatcher)null!));
        Assert.Null(exception);
    }

    [Fact]
    public void ApplyDispatchBehavior_NullServiceHostBase()
    {
        var behavior = new TenantPropagationBehavior<string>(new StubTenantIdentificationStrategy());
        var ex = Assert.Throws<ArgumentNullException>(() => behavior.ApplyDispatchBehavior(null!, (ServiceHostBase)null!));
        Assert.Equal("serviceHostBase", ex.ParamName);
    }

    [Fact]
    public void Ctor_NullContainerProviderFunction()
    {
        Assert.Throws<ArgumentNullException>(() => new TenantPropagationBehavior<string>(null!));
    }

    [Fact]
    public void Validate_EndpointOverload()
    {
        var behavior = new TenantPropagationBehavior<string>(new StubTenantIdentificationStrategy());

        var exception = Record.Exception(() => behavior.Validate(null!));
        Assert.Null(exception);
    }

    [Fact]
    public void Validate_ServiceOverload()
    {
        var behavior = new TenantPropagationBehavior<string>(new StubTenantIdentificationStrategy());

        var exception = Record.Exception(() => behavior.Validate(null!, null!));
        Assert.Null(exception);
    }
}
