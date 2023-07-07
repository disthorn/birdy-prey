using System;
using UnityEngine;

namespace Gmtk23.Input
{
    [Serializable]
    public struct InputType
    {
        public InputType(bool value)
        {
            _isTrue = value;
            _startTime = Time.time;
        }

        public bool isTrue
        {
            get
            {
                if (_isTrue)
                    return !(Time.time - _startTime >= 0.0001);

                return false;
            }
            set { _isTrue = value; }
        }

        private bool _isTrue;

        [SerializeField]
        private float _startTime;

        public static bool operator ==(InputType operand1, bool operand2)
        {
            return operand1.isTrue == operand2;
        }

        public static bool operator !=(InputType operand1, bool operand2)
        {
            return !(operand1 == operand2);
        }

        public static bool operator true(InputType operand1)
        {
            return operand1.isTrue;
        }

        public static bool operator false(InputType operand1)
        {
            return operand1.isTrue;
        }

        public static InputType operator |(InputType operand1, InputType operand2)
        {
            return operand1.isTrue | operand2._isTrue;
        }

        public static InputType operator &(InputType operand1, InputType operand2)
        {
            return operand1.isTrue & operand2.isTrue;
        }

        public static implicit operator InputType(bool value)
        {
            return new InputType(value);
        }

        public override bool Equals(object obj)
        {
            return isTrue.Equals(obj);
        }

        public override int GetHashCode()
        {
            return isTrue.GetHashCode();
        }
    }
}
