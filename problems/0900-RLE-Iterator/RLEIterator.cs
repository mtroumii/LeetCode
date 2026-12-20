using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.problems._0900_RLE_Iterator
{
   
        public class RLEIterator
        {

            private string  _decodedString = "";
            public RLEIterator(int[] encoding)
            {
                _decodeEncoding(encoding);
            }

        public int Next(int n)

        {
            if (_decodedString.Length <= n)
            {
                return -1;
            }
            char ToReturn  = _decodedString[n - 1];
            _decodedString = _decodedString.Remove(0, n);
            return ToReturn - '0';
        }
        private void  _decodeEncoding(int[] encoding)
            {
                for (int  i = 0; i < encoding.Count() - 1; i += 2)
                {
                _decodedString += new string(encoding[i + 1].ToString()[0], encoding[i]);
                }
            }
        }

    }
