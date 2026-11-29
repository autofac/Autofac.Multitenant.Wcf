// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Xunit;

namespace Autofac.Multitenant.Wcf.Specification.Test;

public class OperationContextTenantIdentificationTests
{
    [Fact]
    public void TryIdentifyTenantWithoutOperationContextReturnsFalse()
    {
        var strategy = new OperationContextTenantIdentificationStrategy();
        var success = strategy.TryIdentifyTenant(out _);
        Assert.False(success);
    }
}
