
#nullable enable

namespace ElevenLabs
{
    /// <summary>
    ///
    /// </summary>
    public enum DataCollectionJsonSchemaPropertyType
    {
        /// <summary>
        ///
        /// </summary>
        Boolean,
        /// <summary>
        ///
        /// </summary>
        Integer,
        /// <summary>
        ///
        /// </summary>
        Number,
        /// <summary>
        ///
        /// </summary>
        String,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DataCollectionJsonSchemaPropertyTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DataCollectionJsonSchemaPropertyType value)
        {
            return value switch
            {
                DataCollectionJsonSchemaPropertyType.Boolean => "boolean",
                DataCollectionJsonSchemaPropertyType.Integer => "integer",
                DataCollectionJsonSchemaPropertyType.Number => "number",
                DataCollectionJsonSchemaPropertyType.String => "string",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DataCollectionJsonSchemaPropertyType? ToEnum(string value)
        {
            return value switch
            {
                "boolean" => DataCollectionJsonSchemaPropertyType.Boolean,
                "integer" => DataCollectionJsonSchemaPropertyType.Integer,
                "number" => DataCollectionJsonSchemaPropertyType.Number,
                "string" => DataCollectionJsonSchemaPropertyType.String,
                _ => null,
            };
        }
    }
}