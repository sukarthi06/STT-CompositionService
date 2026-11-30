namespace CompositionService.Application.Exceptions;

// Thrown by IPatientLookup when Clinical can't be reached. Keeps gRPC types out of Application.
public sealed class PatientLookupUnavailableException(Exception inner)
    : Exception("Patient lookup is unavailable.", inner);