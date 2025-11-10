//// a class to validated inputs
//// to be called from a GetInput class

//using System.Globalization;

//namespace CIS207.Input
//{
//    static class InputValidator
//    {
//        public static ValidationResult<int> AsInt(string input)                // returns a validation result for an int
//        {
//            if (TryConvertToInt(input, out int convertedNumber))                      // try to convert the text to numbers
//            { return ValidationResult<int>.Success(convertedNumber); }                             // returns a validation result containing error
//            return ValidationResult<int>.Error("invalid integer");                         // return validated result containing int and no-error falg
//        }
//        public static ValidationResult<double> AsDouble(string input)                // returns a validation result for an int
//        {
//            if (TryConvertToDouble(input, out double convertedNumber))                      // try to convert the text to numbers
//            { return ValidationResult<double>.Success(convertedNumber); }                             // returns a validation result containing error
//            return ValidationResult<double>.Error("invalid double");                         // return validated result containing int and no-error falg
//        }

//        public static ValidationResult<decimal> AsDecimal(string input)                // returns a validation result for an int
//        {
//            if (TryConvertToDecimal(input, out decimal convertedNumber))                      // try to convert the text to numbers
//            { return ValidationResult<decimal>.Success(convertedNumber); }                             // returns a validation result containing error
//            return ValidationResult<decimal>.Error("invalid decimal");                         // return validated result containing int and no-error falg
//        }

//        public static ValidationResult<string> AsString(string input)                // returns a validation result for an int
//        {
//            string convertedText = input.Trim();

//            if (!string.IsNullOrEmpty(convertedText))                      // try to convert the text to numbers
//            { return ValidationResult<string>.Success(convertedText); }                             // returns a validation result containing error
//            return ValidationResult<string>.Error("invalid string");                         // return validated result containing int and no-error falg
//        }


//        private static bool TryConvertToInt(string _inputNumber, out int _convertedNumber)                // tries to parse int, returns true for success, false for fail
//        {
//            return int.TryParse(
//                            _inputNumber,
//                            NumberStyles.Integer,                                                       // allows leading & trailing white space & negative
//                            CultureInfo.InvariantCulture,                                               // use "." as decimal separator
//                            out _convertedNumber
//                        );
//        }

//        private static bool TryConvertToDouble(string _inputNumber, out double _convertedNumber)                // tries to parse double, returns true for success, false for fail
//        {
//            return double.TryParse(
//                            _inputNumber,
//                            NumberStyles.Number,                                                       // allows leading & trailing white space & negative
//                            CultureInfo.InvariantCulture,                                               // use "." as decimal separator
//                            out _convertedNumber
//                        );
//        }

//        private static bool TryConvertToDecimal(string _inputNumber, out decimal _convertedNumber)                // tries to parse decimal, returns true for success, false for fail
//        {
//            return decimal.TryParse(
//                            _inputNumber,
//                            NumberStyles.Number,                                                       // allows leading & trailing white space & negative
//                            CultureInfo.InvariantCulture,                                               // use "." as decimal separator
//                            out _convertedNumber
//                        );
//        }

//    }
//}


