using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Data;

namespace ChildrenCenter.Helpers
{
    public class PrintHelper
    {
        private DataGridView dataGridView;
        private string documentTitle;
        private Font printFont;
        private Font headerFont;
        private Font titleFont;
        private int currentRow;
        private int pageNumber;

        public PrintHelper(DataGridView dgv, string title)
        {
            dataGridView = dgv;
            documentTitle = title;
            printFont = new Font("Arial", 9);
            headerFont = new Font("Arial", 10, FontStyle.Bold);
            titleFont = new Font("Arial", 14, FontStyle.Bold);
            currentRow = 0;
            pageNumber = 1;
        }

        public void Print()
        {
            try
            {
                PrintDocument printDoc = new PrintDocument();
                printDoc.DefaultPageSettings.Landscape = true; // Устанавливаем горизонтальную ориентацию
                printDoc.PrintPage += PrintDoc_PrintPage;

                PrintDialog printDialog = new PrintDialog();
                printDialog.Document = printDoc;

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    currentRow = 0;
                    pageNumber = 1;
                    printDoc.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка печати: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void PrintPreview()
        {
            try
            {
                PrintDocument printDoc = new PrintDocument();
                printDoc.DefaultPageSettings.Landscape = true; // Устанавливаем горизонтальную ориентацию
                printDoc.PrintPage += PrintDoc_PrintPage;

                PrintPreviewDialog previewDialog = new PrintPreviewDialog();
                previewDialog.Document = printDoc;
                previewDialog.WindowState = FormWindowState.Maximized;

                currentRow = 0;
                pageNumber = 1;
                previewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка предварительного просмотра: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float leftMargin = e.MarginBounds.Left;
            float topMargin = e.MarginBounds.Top;
            float rightMargin = e.MarginBounds.Right;
            float bottomMargin = e.MarginBounds.Bottom;
            float pageWidth = e.MarginBounds.Width;
            float pageHeight = e.MarginBounds.Height;

            float yPos = topMargin;
            float lineHeight = printFont.GetHeight(g);

            // Заголовок документа - выравнивание по левому краю
            g.DrawString(documentTitle, titleFont, Brushes.Black, leftMargin, yPos);
            yPos += titleFont.GetHeight(g) + 10;

            // Дата печати
            string dateString = $"Дата печати: {DateTime.Now:dd.MM.yyyy HH:mm}";
            g.DrawString(dateString, printFont, Brushes.Black, leftMargin, yPos);
            yPos += lineHeight + 10;

            // Номер страницы - выравнивание по правому краю
            string pageString = $"Страница {pageNumber}";
            SizeF pageSize = g.MeasureString(pageString, printFont);
            g.DrawString(pageString, printFont, Brushes.Black, rightMargin - pageSize.Width, yPos);
            yPos += lineHeight + 15;

            // Линия разделитель
            g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
            yPos += 10;

            if (dataGridView.Rows.Count == 0)
            {
                g.DrawString("Нет данных для печати", printFont, Brushes.Black, leftMargin, yPos);
                return;
            }

            // Вычисляем ширину колонок
            float[] columnWidths = CalculateColumnWidths(g, pageWidth);

            // Печатаем заголовки колонок (только на первой странице или если это первая строка на новой странице)
            if (currentRow == 0)
            {
                float xPos = leftMargin;
                for (int i = 0; i < dataGridView.Columns.Count; i++)
                {
                    if (dataGridView.Columns[i].Visible)
                    {
                        string headerText = dataGridView.Columns[i].HeaderText;
                        RectangleF headerRect = new RectangleF(xPos, yPos, columnWidths[i], lineHeight + 5);

                        // Фон заголовка
                        g.FillRectangle(Brushes.LightGray, headerRect);
                        g.DrawRectangle(Pens.Black, Rectangle.Round(headerRect));

                        // Текст заголовка
                        StringFormat sf = new StringFormat();
                        sf.Alignment = StringAlignment.Center;
                        sf.LineAlignment = StringAlignment.Center;
                        g.DrawString(headerText, headerFont, Brushes.Black, headerRect, sf);

                        xPos += columnWidths[i];
                    }
                }
                yPos += lineHeight + 10;
            }

            // Печатаем строки данных
            while (currentRow < dataGridView.Rows.Count && yPos + lineHeight < bottomMargin)
            {
                if (dataGridView.Rows[currentRow].Visible)
                {
                    float xPos = leftMargin;
                    for (int i = 0; i < dataGridView.Columns.Count; i++)
                    {
                        if (dataGridView.Columns[i].Visible)
                        {
                            string cellText = dataGridView.Rows[currentRow].Cells[i].Value?.ToString() ?? "";
                            RectangleF cellRect = new RectangleF(xPos, yPos, columnWidths[i], lineHeight + 2);

                            // Рамка ячейки
                            g.DrawRectangle(Pens.Black, Rectangle.Round(cellRect));

                            // Текст ячейки
                            StringFormat sf = new StringFormat();
                            sf.Alignment = StringAlignment.Near;
                            sf.LineAlignment = StringAlignment.Center;
                            sf.Trimming = StringTrimming.EllipsisCharacter;
                            g.DrawString(cellText, printFont, Brushes.Black, cellRect, sf);

                            xPos += columnWidths[i];
                        }
                    }
                    yPos += lineHeight + 2;
                }
                currentRow++;
            }

            // Проверяем, нужна ли еще одна страница
            if (currentRow < dataGridView.Rows.Count)
            {
                e.HasMorePages = true;
                pageNumber++;
            }
            else
            {
                e.HasMorePages = false;

                // Добавляем итоговую информацию на последней странице
                yPos += 20;
                string totalString = $"Всего записей: {dataGridView.Rows.Count}";
                g.DrawString(totalString, headerFont, Brushes.Black, leftMargin, yPos);
            }
        }

        private float[] CalculateColumnWidths(Graphics g, float totalWidth)
        {
            int visibleColumnCount = 0;
            foreach (DataGridViewColumn col in dataGridView.Columns)
            {
                if (col.Visible) visibleColumnCount++;
            }

            float[] widths = new float[dataGridView.Columns.Count];
            float availableWidth = totalWidth - (visibleColumnCount * 1); // 1 пиксель на границу

            // Сначала вычисляем минимальные ширины
            float totalMinWidth = 0;
            for (int i = 0; i < dataGridView.Columns.Count; i++)
            {
                if (dataGridView.Columns[i].Visible)
                {
                    string headerText = dataGridView.Columns[i].HeaderText;
                    float minWidth = g.MeasureString(headerText, headerFont).Width + 10;
                    widths[i] = minWidth;
                    totalMinWidth += minWidth;
                }
            }

            // Если есть свободное место, распределяем его пропорционально
            if (totalMinWidth < availableWidth)
            {
                float extraWidth = availableWidth - totalMinWidth;
                for (int i = 0; i < dataGridView.Columns.Count; i++)
                {
                    if (dataGridView.Columns[i].Visible)
                    {
                        widths[i] += extraWidth / visibleColumnCount;
                    }
                }
            }

            return widths;
        }
    }
}
