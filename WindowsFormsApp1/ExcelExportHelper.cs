using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Text;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;

namespace ChildrenCenter.Helpers
{
    public class ExcelExportHelper
    {
        public static void ExportDataGridViewToExcel(DataGridView dgv, string fileName, string sheetName = "Данные")
        {
            try
            {
                // Создаем XML-документ в формате Excel 2003 с автоподгонкой колонок
                StringBuilder excelContent = new StringBuilder();
                excelContent.AppendLine("<?xml version=\"1.0\"?>");
                excelContent.AppendLine("<?mso-application progid=\"Excel.Sheet\"?>");
                excelContent.AppendLine("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\"");
                excelContent.AppendLine(" xmlns:o=\"urn:schemas-microsoft-com:office:office\"");
                excelContent.AppendLine(" xmlns:x=\"urn:schemas-microsoft-com:office:excel\"");
                excelContent.AppendLine(" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\"");
                excelContent.AppendLine(" xmlns:html=\"http://www.w3.org/TR/REC-html40\">");

                // Добавляем стили
                excelContent.AppendLine(" <Styles>");
                excelContent.AppendLine("  <Style ss:ID=\"HeaderStyle\">");
                excelContent.AppendLine("   <Font ss:Bold=\"1\"/>");
                excelContent.AppendLine("   <Interior ss:Color=\"#CCCCCC\" ss:Pattern=\"Solid\"/>");
                excelContent.AppendLine("   <Borders>");
                excelContent.AppendLine("    <Border ss:Position=\"Bottom\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/>");
                excelContent.AppendLine("    <Border ss:Position=\"Left\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/>");
                excelContent.AppendLine("    <Border ss:Position=\"Right\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/>");
                excelContent.AppendLine("    <Border ss:Position=\"Top\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/>");
                excelContent.AppendLine("   </Borders>");
                excelContent.AppendLine("   <Alignment ss:Horizontal=\"Center\" ss:Vertical=\"Center\" ss:WrapText=\"1\"/>");
                excelContent.AppendLine("  </Style>");
                excelContent.AppendLine("  <Style ss:ID=\"DataStyle\">");
                excelContent.AppendLine("   <Borders>");
                excelContent.AppendLine("    <Border ss:Position=\"Bottom\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/>");
                excelContent.AppendLine("    <Border ss:Position=\"Left\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/>");
                excelContent.AppendLine("    <Border ss:Position=\"Right\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/>");
                excelContent.AppendLine("    <Border ss:Position=\"Top\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\"/>");
                excelContent.AppendLine("   </Borders>");
                excelContent.AppendLine("   <Alignment ss:Vertical=\"Center\" ss:WrapText=\"1\"/>");
                excelContent.AppendLine("  </Style>");
                excelContent.AppendLine(" </Styles>");

                excelContent.AppendLine(" <Worksheet ss:Name=\"" + sheetName + "\">");
                excelContent.AppendLine("  <Table>");

                // Вычисляем ширину колонок на основе содержимого
                var columnWidths = CalculateColumnWidths(dgv);

                // Добавляем определения колонок с автоподгонкой ширины
                foreach (var width in columnWidths)
                {
                    excelContent.AppendLine($"   <Column ss:AutoFitWidth=\"1\" ss:Width=\"{width}\"/>");
                }

                // Добавляем заголовки
                excelContent.Append("   <Row ss:AutoFitHeight=\"1\">");
                foreach (DataGridViewColumn column in dgv.Columns)
                {
                    if (column.Visible)
                    {
                        string headerText = column.HeaderText.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
                        excelContent.Append("<Cell ss:StyleID=\"HeaderStyle\"><Data ss:Type=\"String\">" + headerText + "</Data></Cell>");
                    }
                }
                excelContent.AppendLine("</Row>");

                // Добавляем данные
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        excelContent.Append("   <Row ss:AutoFitHeight=\"1\">");
                        foreach (DataGridViewColumn column in dgv.Columns)
                        {
                            if (column.Visible)
                            {
                                string cellValue = row.Cells[column.Index].Value?.ToString() ?? "";
                                cellValue = cellValue.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
                                excelContent.Append("<Cell ss:StyleID=\"DataStyle\"><Data ss:Type=\"String\">" + cellValue + "</Data></Cell>");
                            }
                        }
                        excelContent.AppendLine("</Row>");
                    }
                }

                excelContent.AppendLine("  </Table>");
                excelContent.AppendLine("  <WorksheetOptions xmlns=\"urn:schemas-microsoft-com:office:excel\">");
                excelContent.AppendLine("   <Print>");
                excelContent.AppendLine("    <ValidPrinterInfo/>");
                excelContent.AppendLine("    <PaperSizeIndex>9</PaperSizeIndex>");
                excelContent.AppendLine("    <HorizontalResolution>600</HorizontalResolution>");
                excelContent.AppendLine("    <VerticalResolution>600</VerticalResolution>");
                excelContent.AppendLine("   </Print>");
                excelContent.AppendLine("   <Selected/>");
                excelContent.AppendLine("   <FreezePanes/>");
                excelContent.AppendLine("   <FrozenNoSplit/>");
                excelContent.AppendLine("   <SplitHorizontal>1</SplitHorizontal>");
                excelContent.AppendLine("   <TopRowBottomPane>1</TopRowBottomPane>");
                excelContent.AppendLine("   <ActivePane>2</ActivePane>");
                excelContent.AppendLine("   <Panes>");
                excelContent.AppendLine("    <Pane>");
                excelContent.AppendLine("     <Number>3</Number>");
                excelContent.AppendLine("    </Pane>");
                excelContent.AppendLine("    <Pane>");
                excelContent.AppendLine("     <Number>2</Number>");
                excelContent.AppendLine("     <ActiveRow>0</ActiveRow>");
                excelContent.AppendLine("    </Pane>");
                excelContent.AppendLine("   </Panes>");
                excelContent.AppendLine("   <ProtectObjects>False</ProtectObjects>");
                excelContent.AppendLine("   <ProtectScenarios>False</ProtectScenarios>");
                excelContent.AppendLine("  </WorksheetOptions>");
                excelContent.AppendLine(" </Worksheet>");
                excelContent.AppendLine("</Workbook>");

                // Сохраняем файл с расширением .xls
                string excelFileName = Path.ChangeExtension(fileName, ".xls");
                File.WriteAllText(excelFileName, excelContent.ToString(), Encoding.UTF8);

                MessageBox.Show($"Данные успешно экспортированы в файл:\n{excelFileName}\n\nФайл будет открыт в Excel с автоподгонкой размеров ячеек.",
                    "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Открываем файл
                try
                {
                    System.Diagnostics.Process.Start(excelFileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось открыть файл: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static List<double> CalculateColumnWidths(DataGridView dgv)
        {
            var widths = new List<double>();

            foreach (DataGridViewColumn column in dgv.Columns)
            {
                if (column.Visible)
                {
                    double maxWidth = 50; // Минимальная ширина

                    // Проверяем ширину заголовка
                    double headerWidth = column.HeaderText.Length * 8 + 20;
                    if (headerWidth > maxWidth)
                        maxWidth = headerWidth;

                    // Проверяем ширину данных (берем первые 10 строк для оценки)
                    int rowsToCheck = Math.Min(10, dgv.Rows.Count);
                    for (int i = 0; i < rowsToCheck; i++)
                    {
                        if (!dgv.Rows[i].IsNewRow)
                        {
                            string cellValue = dgv.Rows[i].Cells[column.Index].Value?.ToString() ?? "";
                            double cellWidth = cellValue.Length * 7 + 15;
                            if (cellWidth > maxWidth)
                                maxWidth = cellWidth;
                        }
                    }

                    // Ограничиваем максимальную ширину
                    if (maxWidth > 300)
                        maxWidth = 300;

                    widths.Add(maxWidth);
                }
            }

            return widths;
        }

        // Альтернативный метод для создания улучшенного CSV
        public static void ExportDataGridViewToCSV(DataGridView dgv, string fileName, string sheetName = "Данные")
        {
            try
            {
                // Создаем CSV файл с разделителями точка с запятой
                StringBuilder csvContent = new StringBuilder();

                // Добавляем заголовки
                var headers = new List<string>();
                foreach (DataGridViewColumn column in dgv.Columns)
                {
                    if (column.Visible)
                    {
                        headers.Add($"\"{column.HeaderText}\"");
                    }
                }
                csvContent.AppendLine(string.Join(";", headers));

                // Добавляем данные
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        var values = new List<string>();
                        foreach (DataGridViewColumn column in dgv.Columns)
                        {
                            if (column.Visible)
                            {
                                var cellValue = row.Cells[column.Index].Value?.ToString() ?? "";
                                // Экранируем кавычки
                                cellValue = cellValue.Replace("\"", "\"\"");
                                values.Add($"\"{cellValue}\"");
                            }
                        }
                        csvContent.AppendLine(string.Join(";", values));
                    }
                }

                // Сохраняем файл с расширением .csv
                string csvFileName = Path.ChangeExtension(fileName, ".csv");

                // Сохраняем с BOM для корректного отображения русских символов в Excel
                byte[] csvBytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csvContent.ToString())).ToArray();
                File.WriteAllBytes(csvFileName, csvBytes);

                MessageBox.Show($"Данные успешно экспортированы в файл:\n{csvFileName}\n\nФайл будет открыт в Excel.",
                    "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Открываем файл
                try
                {
                    System.Diagnostics.Process.Start(csvFileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось открыть файл: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void ExportDataGridViewToHtml(DataGridView dgv, string fileName, string title = "Отчет")
        {
            try
            {
                StringBuilder htmlContent = new StringBuilder();

                // HTML заголовок
                htmlContent.AppendLine("<!DOCTYPE html>");
                htmlContent.AppendLine("<html>");
                htmlContent.AppendLine("<head>");
                htmlContent.AppendLine("<meta charset='utf-8'>");
                htmlContent.AppendLine($"<title>{title}</title>");
                htmlContent.AppendLine("<style>");
                htmlContent.AppendLine("body { font-family: Arial, sans-serif; margin: 20px; }");
                htmlContent.AppendLine("h1 { color: #333; text-align: left; }");
                htmlContent.AppendLine("table { border-collapse: collapse; width: 100%; margin-top: 20px; table-layout: auto; }");
                htmlContent.AppendLine("th, td { border: 1px solid #ddd; padding: 8px; text-align: left; white-space: nowrap; }");
                htmlContent.AppendLine("th { background-color: #f2f2f2; font-weight: bold; }");
                htmlContent.AppendLine("tr:nth-child(even) { background-color: #f9f9f9; }");
                htmlContent.AppendLine(".info { margin-top: 20px; font-size: 12px; color: #666; }");
                htmlContent.AppendLine("@media print { table { font-size: 10px; } th, td { padding: 4px; } }");
                htmlContent.AppendLine("</style>");
                htmlContent.AppendLine("</head>");
                htmlContent.AppendLine("<body>");

                // Заголовок
                htmlContent.AppendLine($"<h1>{title}</h1>");
                htmlContent.AppendLine($"<p>Дата создания: {DateTime.Now:dd.MM.yyyy HH:mm}</p>");

                // Таблица
                htmlContent.AppendLine("<table>");

                // Заголовки
                htmlContent.AppendLine("<thead><tr>");
                foreach (DataGridViewColumn column in dgv.Columns)
                {
                    if (column.Visible)
                    {
                        htmlContent.AppendLine($"<th>{column.HeaderText}</th>");
                    }
                }
                htmlContent.AppendLine("</tr></thead>");

                // Данные
                htmlContent.AppendLine("<tbody>");
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        htmlContent.AppendLine("<tr>");
                        foreach (DataGridViewColumn column in dgv.Columns)
                        {
                            if (column.Visible)
                            {
                                var cellValue = row.Cells[column.Index].Value?.ToString() ?? "";
                                htmlContent.AppendLine($"<td>{cellValue}</td>");
                            }
                        }
                        htmlContent.AppendLine("</tr>");
                    }
                }
                htmlContent.AppendLine("</tbody>");
                htmlContent.AppendLine("</table>");

                // Информация
                htmlContent.AppendLine($"<div class='info'>Всего записей: {dgv.Rows.Count - 1}</div>");
                htmlContent.AppendLine("</body>");
                htmlContent.AppendLine("</html>");

                // Сохраняем файл
                File.WriteAllText(fileName, htmlContent.ToString(), Encoding.UTF8);

                MessageBox.Show($"Данные успешно экспортированы в HTML файл:\n{fileName}",
                    "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Предлагаем открыть файл
                var result = MessageBox.Show("Открыть файл в браузере?", "Открыть файл",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        System.Diagnostics.Process.Start(fileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Не удалось открыть файл: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
