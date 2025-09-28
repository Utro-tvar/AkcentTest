SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

CREATE OR ALTER PROCEDURE [dbo].sp_GetPersons
	@StatusId INT = 0,
	@DepId INT = 0,
	@PostId INT = 0,
	@LastNamePart NVARCHAR(100) = ''
AS
BEGIN
	SELECT
        p.last_name + ' ' + 
            (LEFT(p.first_name,1) + '.') +
            (CASE WHEN p.second_name IS NULL THEN '' ELSE ' ' + LEFT(p.second_name,1) + '.' END)
            AS [Name],
        s.[name] AS [Status],
        d.[name] AS [Department],
        post.[name] AS [Post],
        p.date_employ AS [DateEmploy],
        p.date_uneploy AS [DateUnemploy]
    FROM [dbo].[persons] p
    JOIN [dbo].[status] s ON p.[status] = s.id
    JOIN [dbo].[deps] d ON p.id_dep = d.id
    JOIN [dbo].[posts] post ON p.id_post = post.id
    WHERE 
        (@StatusId = 0 OR @StatusId = p.[status])
        AND (@DepId = 0 OR @DepId = p.id_dep)
        AND (@PostId = 0 OR @PostId = p.id_post)
        AND (@LastNamePart = '' OR p.last_name LIKE '%' + @LastNamePart + '%');
END
GO