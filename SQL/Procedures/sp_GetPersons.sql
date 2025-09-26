SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

CREATE OR ALTER PROCEDURE [dbo].sp_GetPersons
	@SortBy NVARCHAR(100) = NULL,
	@StatusId INT = NULL,
	@DepId INT = NULL,
	@PostId INT = NULL,
	@LastNamePart NVARCHAR(100) = NULL
AS
BEGIN
	WITH PersonsCTE AS
	(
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
			(@StatusId IS NULL OR @StatusId = p.[status]) AND
			(@DepId IS NULL OR @DepId = p.id_dep) AND
			(@PostId IS NULL OR @PostId = p.id_post) AND
			(@LastNamePart IS NULL OR p.last_name LIKE '%' + @LastNamePart + '%')
	)
	SELECT * FROM PersonsCTE
	ORDER BY
		CASE WHEN @SortBy = 'Name' THEN [Name] END,
		CASE WHEN @SortBy = 'Status' THEN [Status] END,
		CASE WHEN @SortBy = 'Dep' THEN [Department] END,
		CASE WHEN @SortBy = 'Post' THEN [Post] END,
		CASE WHEN @SortBy = 'DateEmploy' THEN [DateEmploy] END,
		CASE WHEN @SortBy = 'DateUnemploy' THEN [DateUnemploy] END;
END
GO