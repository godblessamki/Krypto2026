using System.Numerics;

namespace Krypto.Shared;

// Matematické pomocné algoritmy.
public static class MathUtils
{
    // Rozšířený Eukleidův algoritmus: najde x, pro které platí (value * x) mod modulus = 1.
    public static BigInteger ModInverse(BigInteger value, BigInteger modulus)
    {
        BigInteger previousRemainder = modulus;
        BigInteger remainder = value % modulus;

        // koeficienty říkají, kolikrát je v daném zbytku obsažena hodnota value (mod modulus)
        BigInteger previousCoefficient = 0;
        BigInteger coefficient = 1;

        while (remainder != 0)
        {
            BigInteger quotient = previousRemainder / remainder;

            BigInteger nextRemainder = previousRemainder - quotient * remainder;
            previousRemainder = remainder;
            remainder = nextRemainder;

            BigInteger nextCoefficient = previousCoefficient - quotient * coefficient;
            previousCoefficient = coefficient;
            coefficient = nextCoefficient;
        }

        // poslední nenulový zbytek je největší společný dělitel; inverze existuje jen pro 1
        if (previousRemainder != 1)
        {
            throw new ArgumentException("Modulární inverze neexistuje, čísla jsou soudělná.");
        }

        if (previousCoefficient < 0)
        {
            previousCoefficient += modulus;
        }

        return previousCoefficient;
    }
}
