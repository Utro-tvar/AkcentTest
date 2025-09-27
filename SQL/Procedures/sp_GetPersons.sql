SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

CREATE OR ALTER PROCEDURE [dbo].sp_GetPersons
	@StatusId INT = NULL,
	@DepId INT = NULL,
	@PostId INT = NULL,
	@LastNamePart NVARCHAR(100) = NULL
AS
BEGIN
	SELECT
        p.last_name + ' ' + 
            (LEFT(p.first_name,1) + '.') +
            (CASE WHEN p.second_name IS NULL THEN '' ELSE ' ' + LEFT(p.second_name,1) + '.' END)
            AS [name],
        s.[name] AS [status],
        d.[name] AS [department],
        post.[name] AS [post],
        p.date_employ AS [date_employ],
        p.date_uneploy AS [date_unemploy]
    FROM [dbo].[persons] p
    JOIN [dbo].[status] s ON p.[status] = s.id
    JOIN [dbo].[deps] d ON p.id_dep = d.id
    JOIN [dbo].[posts] post ON p.id_post = post.id
    WHERE 
        (@StatusId IS NULL OR @StatusId = p.[status])
        AND (@DepId IS NULL OR @DepId = p.id_dep)
        AND (@PostId IS NULL OR @PostId = p.id_post)
        AND (@LastNamePart IS NULL OR p.last_name LIKE '%' + @LastNamePart + '%');
END
GO