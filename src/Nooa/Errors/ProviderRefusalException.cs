// SPDX-FileCopyrightText: Copyright (c) 2026, NVIDIA CORPORATION & AFFILIATES. All rights reserved.
// SPDX-FileCopyrightText: Copyright (c) 2026 Cristian Bidea
// SPDX-License-Identifier: Apache-2.0
// Ported from: src/nooa/errors/__init__.py

namespace Nooa.Errors;

/// <summary>The provider refused or filtered the current conversation.</summary>
public sealed class ProviderRefusalException(string? providerFinishReason)
    : GenerationException($"The model provider refused this request (finish reason '{providerFinishReason}'). "
        + "Change the conversation history before continuing.")
{
    public string? ProviderFinishReason { get; } = providerFinishReason;
}
