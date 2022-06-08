<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns="http://schemas.microsoft.com/sqlserver/reporting/2005/01/reportdefinition"
    xmlns:rd="http://schemas.microsoft.com/SQLServer/reporting/reportdesigner"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt"
    xmlns:bo="urn:schemas-codeontime-com:data-aquarium"
    exclude-result-prefixes="msxsl"
>
	<xsl:output method="xml" indent="yes"/>
	<xsl:param name="Namespace"/>
	<xsl:variable name="DefaultFieldColumns" select="40"/>
	<xsl:variable name="MinimumFieldColumns" select="16"/>

	<xsl:template match="bo:dataController">
		<xsl:variable name="Fields" select="bo:fields/bo:field"/>
		<xsl:variable name="DataFields" select="bo:views/bo:view[@type='Grid'][1]//bo:dataField[position()&lt;=8]"/>

		<Report xmlns="http://schemas.microsoft.com/sqlserver/reporting/2005/01/reportdefinition" xmlns:rd="http://schemas.microsoft.com/SQLServer/reporting/reportdesigner">
			<DataSources>
				<DataSource Name="{$Namespace}">
					<rd:DataSourceID>0e04e19a-b1dd-4ad1-bd43-174d0d295397</rd:DataSourceID>
					<ConnectionProperties>
						<DataProvider>OLEDB</DataProvider>
						<ConnectString />
					</ConnectionProperties>
				</DataSource>
			</DataSources>
			<ReportParameters>
				<ReportParameter Name="UserName">
					<DataType>String</DataType>
					<Prompt>Report_Parameter_0</Prompt>
					<Hidden>true</Hidden>
				</ReportParameter>
        <ReportParameter Name="Filter">
          <DataType>String</DataType>
          <Prompt>Report_Parameter_1</Prompt>
          <Hidden>false</Hidden>
        </ReportParameter>
			</ReportParameters>
			<rd:DrawGrid>false</rd:DrawGrid>
			<rd:SnapToGrid>false</rd:SnapToGrid>
			<RightMargin>0.75cm</RightMargin>
			<LeftMargin>0.75cm</LeftMargin>
			<BottomMargin>0.75cm</BottomMargin>
			<TopMargin>0.75cm</TopMargin>
			<InteractiveWidth>21cm</InteractiveWidth>
			<InteractiveHeight>29.7cm</InteractiveHeight>
			<PageWidth>21cm</PageWidth>
			<PageHeight>29.7cm</PageHeight>
			<PageHeader>
				<PrintOnFirstPage>true</PrintOnFirstPage>
				<ReportItems>
					<Textbox Name="ReportTitleTextbox">
						<rd:DefaultName>textbox5</rd:DefaultName>
						<Style>
              
							<FontSize>24pt</FontSize>
							<TextAlign>Center</TextAlign>
							<PaddingLeft>2pt</PaddingLeft>
							<PaddingRight>2pt</PaddingRight>
							<PaddingTop>2pt</PaddingTop>
							<PaddingBottom>2pt</PaddingBottom>
						</Style>
						<CanGrow>true</CanGrow>
						<Height>0.375in</Height>
						<Value>
							<xsl:value-of select="@label"/>
						</Value>
					</Textbox>

          <Textbox Name="ParametrosTXT">
            <Top>0.375in</Top>
            <Style>
              <FontSize>8pt</FontSize>
              <PaddingLeft>2pt</PaddingLeft>
              <PaddingRight>2pt</PaddingRight>
              <PaddingTop>2pt</PaddingTop>
              <PaddingBottom>2pt</PaddingBottom>
            </Style>
            <CanGrow>true</CanGrow>
            <Height>0.375in</Height>
            <Value>=Parameters!Filter.Value</Value>
          </Textbox>
          
				</ReportItems>
				<Height>0.60in</Height>
				<PrintOnLastPage>true</PrintOnLastPage>
			</PageHeader>
			<rd:ReportID>9168933f-7fe4-4dac-89eb-8714804b3c85</rd:ReportID>
			<DataSets>
				<DataSet Name="{@name}">
					<Fields>
						<xsl:for-each select="$Fields[not(@onDemand='true')]">
							<Field Name="{@name}">
								<DataField>
									<xsl:value-of select="@name"/>
								</DataField>
								<rd:TypeName>
									<xsl:text>System.</xsl:text>
									<xsl:value-of select="@type"/>
								</rd:TypeName>
							</Field>
						</xsl:for-each>
					</Fields>
					<Query>
						<DataSourceName>
							<xsl:value-of select="$Namespace"/>
						</DataSourceName>
						<CommandText />
					</Query>
				</DataSet>
			</DataSets>
			<Code />
			<Width>7.5in</Width>
			<Body>
				<ReportItems>
					<Table Name="table1">
						<Header>
							<TableRows>
								<TableRow>
									<TableCells>
										<xsl:call-template name="RenderTableCell">
											<xsl:with-param name="Fields" select="$Fields"/>
											<xsl:with-param name="DataFields" select="$DataFields"/>
											<xsl:with-param name="RowType" select="'Header'" />
										</xsl:call-template>
									</TableCells>
									<Height>0.5cm</Height>
								</TableRow>
							</TableRows>
							<RepeatOnNewPage>true</RepeatOnNewPage>
						</Header>
						<Details>
							<TableRows>
								<TableRow>
									<TableCells>
										<xsl:call-template name="RenderTableCell">
											<xsl:with-param name="Fields" select="$Fields"/>
											<xsl:with-param name="DataFields" select="$DataFields"/>
											<xsl:with-param name="RowType" select="'Details'" />
										</xsl:call-template>
									</TableCells>
									<Height>0.5cm</Height>
								</TableRow>
							</TableRows>
						</Details>
						<Footer>
							<TableRows>
								<TableRow>
									<TableCells>
										<xsl:call-template name="RenderTableCell">
											<xsl:with-param name="Fields" select="$Fields"/>
											<xsl:with-param name="DataFields" select="$DataFields"/>
											<xsl:with-param name="RowType" select="'Footer'" />
										</xsl:call-template>
									</TableCells>
									<Height>0.5cm</Height>
								</TableRow>
							</TableRows>
						</Footer>
						<TableColumns>
							<xsl:variable name="TotalColumns" select="sum($DataFields[@columns>=$MinimumFieldColumns]/@columns) + count($DataFields[@columns &lt; $MinimumFieldColumns])*$MinimumFieldColumns + count($DataFields[not(@columns)])*$DefaultFieldColumns"/>
							<xsl:for-each select="$DataFields">
								<xsl:variable name="FieldColumns">
									<xsl:choose>
										<xsl:when test="@columns>$MinimumFieldColumns">
											<xsl:value-of select="@columns"/>
										</xsl:when>
										<xsl:when test="@columns">
											<xsl:value-of select="$MinimumFieldColumns"/>
										</xsl:when>
										<xsl:otherwise>
											<xsl:value-of select="$DefaultFieldColumns"/>
										</xsl:otherwise>
									</xsl:choose>
								</xsl:variable>
								<TableColumn>
									<Width>
										<xsl:value-of select="7.5 * $FieldColumns div $TotalColumns"/>
										<xsl:text>in</xsl:text>
									</Width>
								</TableColumn>
							</xsl:for-each>
						</TableColumns>
					</Table>
				</ReportItems>
				<Height>0.25in</Height>
			</Body>
			<Language>pt-BR</Language>
			<PageFooter>
				<PrintOnFirstPage>true</PrintOnFirstPage>
				<ReportItems>
					<Textbox Name="textbox7">
						<rd:DefaultName>textbox7</rd:DefaultName>
						<Width>9cm</Width>
						<Style>
							<FontStyle>Italic</FontStyle>
							<FontSize>8pt</FontSize>
							<VerticalAlign>Bottom</VerticalAlign>
							<PaddingLeft>2pt</PaddingLeft>
							<PaddingRight>2pt</PaddingRight>
							<PaddingTop>2pt</PaddingTop>
							<PaddingBottom>2pt</PaddingBottom>
						</Style>
						<CanGrow>true</CanGrow>
						<Value>="Impresso: " &amp; CStr(Now()) &amp; " por " &amp; Parameters!UserName.Value</Value>
					</Textbox>
					<Textbox Name="textbox6">
						<rd:DefaultName>textbox6</rd:DefaultName>
						<Style>
							<FontSize>8pt</FontSize>
							<TextAlign>Right</TextAlign>
							<PaddingLeft>2pt</PaddingLeft>
							<PaddingRight>2pt</PaddingRight>
							<PaddingTop>2pt</PaddingTop>
							<PaddingBottom>2pt</PaddingBottom>
						</Style>
						<CanGrow>true</CanGrow>
						<Left>6in</Left>
						<Value>="Página " &amp; CStr(Globals!PageNumber) &amp; " de " &amp; CStr(Globals!TotalPages)</Value>
					</Textbox>
				</ReportItems>
				<Height>0.25in</Height>
				<PrintOnLastPage>true</PrintOnLastPage>
			</PageFooter>
		</Report>
	</xsl:template>

	<xsl:template name="RenderTableCell">
		<xsl:param name="DataFields"/>
		<xsl:param name="Fields"/>
		<xsl:param name="RowType" />
		<xsl:variable name="TotalColumns" select="sum($DataFields[@columns>=$MinimumFieldColumns]/@columns) + count($DataFields[@columns &lt; $MinimumFieldColumns])*$MinimumFieldColumns + count($DataFields[not(@columns)])*$DefaultFieldColumns"/>
		<xsl:for-each select="$DataFields">
			<xsl:variable name="Field" select="$Fields[(current()/@aliasFieldName and @name = current()/@aliasFieldName) or (not(current()/@aliasFieldName) and current()/@fieldName = @name)]"/>
			<xsl:variable name="FieldColumns">
				<xsl:choose>
					<xsl:when test="@columns>$MinimumFieldColumns">
						<xsl:value-of select="@columns"/>
					</xsl:when>
					<xsl:when test="@columns">
						<xsl:value-of select="$MinimumFieldColumns"/>
					</xsl:when>
					<xsl:otherwise>
						<xsl:value-of select="$DefaultFieldColumns"/>
					</xsl:otherwise>
				</xsl:choose>
			</xsl:variable>
			<xsl:variable name="TextBoxName">
				<xsl:value-of select="$Field/@name"/>
				<xsl:choose>
					<xsl:when test="$RowType='Header'">
						<xsl:text>Header</xsl:text>
					</xsl:when>
					<xsl:when test="$RowType='Details'">
						<xsl:text>Details</xsl:text>
					</xsl:when>
					<xsl:when test="$RowType='Footer'">
						<xsl:text>Footer</xsl:text>
					</xsl:when>
				</xsl:choose>
				<xsl:text>TextBox</xsl:text>
			</xsl:variable>
			<TableCell>
				<ReportItems>
					<Textbox Name="{$TextBoxName}">
						<rd:DefaultName>
							<xsl:value-of select="$TextBoxName"/>
						</rd:DefaultName>
						<xsl:if test="$RowType='Header'">
							<Top>0.375in</Top>
						</xsl:if>
						<xsl:variable name="PrecedingColumns" select="sum(preceding-sibling::*[@columns>=$MinimumFieldColumns]/@columns) + count(preceding-sibling::*[@columns &lt; $MinimumFieldColumns])*$MinimumFieldColumns + count(preceding-sibling::*[not(@columns)])*$DefaultFieldColumns"/>
						<Left>
							<xsl:value-of select="7.5 * $PrecedingColumns div $TotalColumns"/>
							<xsl:text>in</xsl:text>
						</Left>
						<Height>0.25in</Height>
						<Width>
							<xsl:value-of select="7.5 * $FieldColumns div $TotalColumns"/>
							<xsl:text>in</xsl:text>
						</Width>
						<Style>
							<FontSize>8pt</FontSize>
							<xsl:if test="$RowType='Details'">
								<xsl:choose>
									<xsl:when test="@dataFormatString">
										<Format>
											<xsl:value-of select="@dataFormatString"/>
										</Format>
									</xsl:when>
									<xsl:when test="$Field/@type='DateTime'">
										<Format>d</Format>
										<TextAlign>Left</TextAlign>
									</xsl:when>
								</xsl:choose>
							</xsl:if>
							<xsl:if test="$RowType='Header'">
								<BorderStyle>
									<Bottom>Solid</Bottom>
									<Top>Solid</Top>
								</BorderStyle>
								<FontWeight>700</FontWeight>
								<VerticalAlign>Top</VerticalAlign>
								<xsl:if test="$Field/@type[not(.='Boolean' or .='String' or .='DateTime')]">
									<TextAlign>Right</TextAlign>
								</xsl:if>
							</xsl:if>
							<xsl:if test="$RowType='Footer'">
								<BorderStyle>
									<Top>Solid</Top>
								</BorderStyle>
							</xsl:if>
							<PaddingLeft>2pt</PaddingLeft>
							<PaddingRight>2pt</PaddingRight>
							<PaddingTop>2pt</PaddingTop>
							<PaddingBottom>2pt</PaddingBottom>
						</Style>
						<ZIndex>1</ZIndex>
						<CanGrow>true</CanGrow>
						<Value>
							<xsl:choose>
								<xsl:when test="$RowType='Header'">
									<xsl:value-of select="$Field/@label"/>
								</xsl:when>
								<xsl:when test="$RowType='Details'">
									<xsl:choose>
										<xsl:when test="$Field/@type[(.='Boolean')]">
											<xsl:text>=IIf(Fields!</xsl:text>
											<xsl:value-of select="$Field/@name"/>
											<xsl:text>.Value=1,"Sim", "Não")</xsl:text>
										</xsl:when>
										<xsl:otherwise>
											<xsl:text>=Fields!</xsl:text>
											<xsl:value-of select="$Field/@name"/>
											<xsl:text>.Value</xsl:text>
										</xsl:otherwise>
									</xsl:choose>
								</xsl:when>
								<xsl:when test="$RowType='Footer'">
									<xsl:choose>
										<xsl:when test="$Field/@type[(.='Double' or .='Int32')]">
											<xsl:text>=Sum(Fields!</xsl:text>
											<xsl:value-of select="$Field/@name"/>
											<xsl:text>.Value)</xsl:text>
										</xsl:when>
									</xsl:choose>
								</xsl:when>
							</xsl:choose>
						</Value>
					</Textbox>
				</ReportItems>
			</TableCell>
		</xsl:for-each>
	</xsl:template>
</xsl:stylesheet>
