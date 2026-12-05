using EyeCamp.Application.Modules.Students.Import.Contracts;

namespace EyeCamp.Application.Modules.Students.Import;

public interface IRosterWorkbook
{
    RosterReadResult ReadRows(Stream stream, int maxRows);
    byte[] CreateTemplate();
}
