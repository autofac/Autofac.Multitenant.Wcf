// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.ServiceModel;
using Autofac.Multitenant.Wcf.DynamicProxy;

namespace Autofac.Multitenant.Wcf.Specification.Test.DynamicProxy;

public class ProxyCreationTests
{
    [ServiceContract]
    public interface IServiceContract
    {
        // Has to be public or Castle.DynamicProxy can't make a proxy.
        [OperationContract]
        void MethodToProxy();
    }

    private class ServiceImplementation : IServiceContract
    {
        public bool ProxyMethodCalled
        {
            get; set;
        }

        public void MethodToProxy()
        {
            this.ProxyMethodCalled = true;
        }
    }

    [Fact]
    public void CreateWcfProxyReturnsProxyThatServiceHostCanHost()
    {
        var generator = new ServiceHostProxyGenerator();
        object target = new ServiceImplementation();
        var interfaceToProxy = typeof(IServiceContract);
        var proxy = generator.CreateWcfProxy(interfaceToProxy, target);

        var exception = Record.Exception(() => new ServiceHost(proxy.GetType(), new Uri("http://localhost:22111/Foo.svc")));
        Assert.Null(exception);
    }
}
