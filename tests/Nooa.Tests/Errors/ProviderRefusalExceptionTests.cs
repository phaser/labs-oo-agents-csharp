// SPDX-FileCopyrightText: Copyright (c) 2026 Cristian Bidea
// SPDX-License-Identifier: Apache-2.0

using Nooa.Errors;

namespace Nooa.Tests.Errors;

public class ProviderRefusalExceptionTests
{
    [Fact]
    public void Refusal_IdentifiesTheReasonAndHowToResume()
    {
        var error = new ProviderRefusalException("refusal");
        Assert.IsAssignableFrom<GenerationException>(error);
        Assert.Equal("refusal", error.ProviderFinishReason);
        Assert.Contains("history", error.Message, StringComparison.Ordinal);
    }
}
