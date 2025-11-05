using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KeyPadConsole_CodeTest
{
    public class KeypadConverter
    {
        private const char SendKey = '#';
        private const char BackspaceKey = '*';
        private const char PauseKey = ' ';

        public string ConvertKeyPresses(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            var result = new StringBuilder();
            char lastChar = '\0';
            int pressCount = 0;

            foreach (char ch in input)
            {
                switch (ch)
                {
                    case SendKey:
                        return result.ToString();

                    case BackspaceKey:
                        if (result.Length > 0)
                        {
                            result.Length -= 1;
                        }
                        pressCount = 0;
                        lastChar = '\0';
                        break;

                    case PauseKey:
                        pressCount = 0;
                        lastChar = '\0';
                        break;

                    default:
                        string letters = KeyPadMappingModel.GetCharactersForDigit(ch);
                        if (!string.IsNullOrEmpty(letters))
                        {
                            if (ch == lastChar)
                            {
                                pressCount++;
                            }
                            else
                            {
                                pressCount = 1;
                                lastChar = ch;
                            }

                            char letter = letters[(pressCount - 1) % letters.Length];

                            if (pressCount > 1 && result.Length > 0)
                            {
                                result[result.Length - 1] = letter;
                            }
                            else
                            {
                                result.Append(letter);
                            }
                        }
                        break;
                }
            }

            return result.ToString();
        }
    }
}
