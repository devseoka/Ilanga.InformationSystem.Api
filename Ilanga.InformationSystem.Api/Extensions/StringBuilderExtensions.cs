using System.Text;

namespace Ilanga.InformationSystem.Api.Extensions
{
    /// <summary>
    /// Provides extension methods for <see cref="StringBuilder"/> to enhance error handling and logging.
    /// </summary>
    public static class StringBuilderExtensions
    {
        /// <summary>
        /// Appends the message of an <see cref="Exception"/> and its inner exception, if present, to the <see cref="StringBuilder"/>.
        /// </summary>
        /// <param name="sb">The <see cref="StringBuilder"/> to append the exception information to.</param>
        /// <param name="exception">The <see cref="Exception"/> whose message and inner exception message will be appended.</param>
        /// <returns>The original <see cref="StringBuilder"/> with the exception information appended.</returns>
        /// <exception cref="ArgumentException">Thrown if the <paramref name="exception"/> string representation is null or empty.</exception>
        public static StringBuilder Append(this StringBuilder sb, Exception exception)
        {
            ArgumentException.ThrowIfNullOrEmpty(exception.ToString());
            sb.Append(string.Join(": ", "Error", exception.Message));
            if (exception.InnerException is not null)
                sb.AppendLine(string.Join(": ", "Detailed Error", exception.InnerException.Message));
            return sb;
        }
    }
}
