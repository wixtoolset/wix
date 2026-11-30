// Copyright (c) .NET Foundation and contributors. All rights reserved. Licensed under the Microsoft Reciprocal License. See LICENSE.TXT file in the project root for full license information.

namespace WixToolset.BootstrapperApplications
{
    using WixToolset.Data;
    using WixToolset.BootstrapperApplications.Symbols;

    public static partial class BalSymbolDefinitions
    {
        public static readonly IntermediateSymbolDefinition WixBalFailureMessage = new(
            BalSymbolDefinitionType.WixBalFailureMessage.ToString(),
            new[]
            {
                new IntermediateFieldDefinition(nameof(WixBalFailureMessageSymbolFields.Code), IntermediateFieldType.Number),
                new IntermediateFieldDefinition(nameof(WixBalFailureMessageSymbolFields.Message), IntermediateFieldType.String),
            },
            typeof(WixBalFailureMessageSymbol));
    }
}

namespace WixToolset.BootstrapperApplications.Symbols
{
    using WixToolset.Data;

    public enum WixBalFailureMessageSymbolFields
    {
        Code,
        Message,
    }

    public class WixBalFailureMessageSymbol : IntermediateSymbol
    {
        public WixBalFailureMessageSymbol() : base(BalSymbolDefinitions.WixBalFailureMessage, null, null)
        {
        }

        public WixBalFailureMessageSymbol(SourceLineNumber sourceLineNumber) : base(BalSymbolDefinitions.WixBalFailureMessage, sourceLineNumber, null)
        {
        }

        public IntermediateField this[WixBalFailureMessageSymbolFields index] => this.Fields[(int)index];

        public int Code
        {
            get => this.Fields[(int)WixBalFailureMessageSymbolFields.Code].AsNumber();
            set => this.Set((int)WixBalFailureMessageSymbolFields.Code, value);
        }

        public string Message
        {
            get => this.Fields[(int)WixBalFailureMessageSymbolFields.Message].AsString();
            set => this.Set((int)WixBalFailureMessageSymbolFields.Message, value);
        }
    }
}
