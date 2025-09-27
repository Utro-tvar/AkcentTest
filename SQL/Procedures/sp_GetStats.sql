SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

CREATE OR ALTER PROCEDURE [dbo].sp_GetStats
	@StartDate DATE = '1900-01-01',
	@EndDate DATE = '2100-01-01',
	@StatusId INT = NULL,
	@Employed BIT
AS
BEGIN
	WITH StatisticsCTE AS 
	(
		SELECT 
			CASE WHEN @Employed = 1 THEN CAST(p.date_employ AS DATE) ELSE CAST(p.date_uneploy AS DATE) END as [day],
			COUNT(*) as [number]
		FROM [dbo].[persons] p
		JOIN [dbo].[status] s ON p.[status] = s.id
		WHERE
			(@StatusId IS NULL OR p.[status] = @StatusId) AND
			((CASE WHEN @Employed = 1 THEN p.date_employ ELSE p.date_uneploy END) BETWEEN @StartDate AND DATEADD(DAY, 1, @EndDate))
		GROUP BY
			CASE WHEN @Employed = 1 THEN CAST(p.date_employ AS DATE) ELSE CAST(p.date_uneploy AS DATE) END
	)
	SELECT * FROM StatisticsCTE
	ORDER BY [day] ASC;
END
GO