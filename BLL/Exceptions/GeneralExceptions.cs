using System;

namespace BLL.Exceptions
{
    public class GeneralExceptions : Exception
    {
        public GeneralExceptions(string message) : base(message) { }
    }

    public class EntityNotFoundException : GeneralExceptions
    {
        public EntityNotFoundException(string message) : base(message) { }
    }

    public class DuplicateEntityException : GeneralExceptions
    {
        public DuplicateEntityException(string message) : base(message) { }
    }

    public class InvalidInputException : GeneralExceptions
    {
        public InvalidInputException(string message) : base(message) { }
    }

    public class SeatAlreadyBookedException : GeneralExceptions
    {
        public SeatAlreadyBookedException(string message) : base(message) { }
    }

    public class SeatNotFoundException : GeneralExceptions
    {
        public SeatNotFoundException(string message) : base(message) { }
    }

    public class WagonHasBookedSeatsException : GeneralExceptions
    {
        public WagonHasBookedSeatsException(string message) : base(message) { }
    }

    public class BookingConflictException : GeneralExceptions
    {
        public BookingConflictException(string message) : base(message) { }
    }

    public class PersistenceException : GeneralExceptions
    {
        public PersistenceException(string message, Exception? inner = null) : base(message) { }
    }
}
