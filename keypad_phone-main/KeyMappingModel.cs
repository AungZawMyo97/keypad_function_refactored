using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KeyPadConsole_CodeTest
{
	public class KeyPadMappingModel
	{
		private static readonly IReadOnlyDictionary<char, string> _mappings = new Dictionary<char, string>
		{
			{ '0', " "},
			{ '1', "&'(" },
			{ '2', "ABC" },
			{ '3', "DEF" },
			{ '4', "GHI" },
			{ '5', "JKL" },
			{ '6', "MNO" },
			{ '7', "PQRS" },
			{ '8', "TUV" },
			{ '9', "WXYZ" }
		};

        public static string GetCharactersForDigit(char digit)
        {
            if (_mappings.TryGetValue(digit, out string? characters))
            {
                return characters;
            }
            return string.Empty;
        }

        public static bool IsMappableKey(char digit)
        {
            return _mappings.ContainsKey(digit);
        }
    }
}
