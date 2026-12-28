using Cubase.Macro.Models;
using Cubase.Macro.Services.Scripts;
using Cubase.Macro.Services.Scripts.Functions;
using Cubase.Macro.Services.Scripts.MainService;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace Cubase.Macro.Forms.Scripts.Editor
{
    public class ScriptEditor : RichTextBox
    {
        // ==========================================
        // WINDOWS / RICHEDIT
        // ==========================================

        private const int EM_GETSCROLLPOS = 0x04DD;
        private const int EM_SETSCROLLPOS = 0x04DE;
        private const int EM_GETTEXTRANGE = 0x044B;
        private const int WM_SETREDRAW = 0x000B;

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct CHARRANGE
        {
            public int cpMin;
            public int cpMax;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct TEXTRANGE
        {
            public CHARRANGE chrg;
            public IntPtr lpstrText;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int msg,
            IntPtr wParam,
            ref POINT lParam);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int msg,
            IntPtr wParam,
            IntPtr lParam);
        // ==================================================
        // Public Function properties 
        // ==================================================

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public HashSet<string> ScriptCommands { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public HashSet<string> ImportedFunctionNames { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<FunctionDeclaration>? ScriptFunctions { get; set; } = null;


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ScriptFunctionModelCollection Functions { get; set; } = new();

        // ==========================================
        // SERVICES
        // ==========================================

        private readonly IServiceProvider serviceProvider;

        private readonly IScriptService scriptService;

        // ==========================================
        // EDITOR STATE
        // ==========================================

        private bool isColorizing;

        private readonly System.Windows.Forms.Timer colorizeTimer =
            new() { Interval = 75 };

        private Action<string> OnError;

        // ==========================================
        // SYNTAX DEFINITIONS
        // ==========================================

        private static readonly HashSet<string> Keywords =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "if",
                "then",
                "else",
                "end",
                "end if",
                "while",
                "end while",
                "exit",
                "var",
                "result",
                "end function",
                "and",
                "or",
                "return",
                "true",
                "false",
                "foreach",
                "end foreach",
                "class",
                "end class",
                "property",
                "as",
                "new",
                "string",
                "number",
                "boolean",
                "bool",
                "object",
                "list",
                "any",
                "list"
            };

        //private static readonly Regex CommentRegex = new(
        //    @"(?://|\\\\).*$",
        //    RegexOptions.Multiline | RegexOptions.Compiled);

        private static readonly Regex CommentRegex = new(
            @"(?<!/)//(?!/).*$",
            RegexOptions.Multiline | RegexOptions.Compiled);

        private static readonly Regex DocCommentRegex = new(
            @"^[ \t]*///.*$",
            RegexOptions.Multiline | RegexOptions.Compiled);

        private static readonly Regex StringLiteralRegex = new(
            @"""(?:\\.|[^""\\\r\n])*""",
            RegexOptions.Compiled);

        private static readonly Regex KeywordRegex = new(
            @"\bend\s+(?:if|while|function|foreach|class)\b|\b(?:if|then|else|var|while|exit|return|and|or|true|false|foreach|as|new|string|number|boolean|bool|object|list|any)\b",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex FunctionCallRegex = new(
            @"\b([A-Za-z_][A-Za-z0-9_]*)\s*(?=\()",
            RegexOptions.Compiled);

        private static readonly Regex FunctionKeywordRegex = new(
            @"\bfunction\b",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // Class and property declarations are highlighted separately from
        // ordinary language keywords and function calls.
        private static readonly Regex ClassDeclarationRegex = new(
            @"\bclass\s+([A-Za-z_][A-Za-z0-9_]*)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex PropertyDeclarationRegex = new(
            @"\bproperty\s+([A-Za-z_][A-Za-z0-9_]*)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // Cached regex for known Cubase commands.
        private Regex? knownCommandsRegex;

        // ==========================================
        // COLOURS
        // ==========================================

        private Color DefaultTextColor { get; set; } = Color.White;
        private Color CommentColor { get; set; } = Color.Green;

        private Color DocCommentColor { get; set; } = Color.LightGray;
        private Color StringColor { get; set; } = Color.SandyBrown;
        private Color FunctionColor { get; set; } = Color.Cyan;
        private Color KeywordColor { get; set; } = Color.Yellow;
        private Color ClassColor { get; set; } = Color.Yellow;
        private Color PropertyColor { get; set; } = Color.LightSkyBlue;

        private int indentSize = 4;

        // ==========================================
        // FORMATTING
        // ==========================================

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int IndentSize
        {
            get => indentSize;
            set => indentSize = Math.Max(1, value);
        }

        private static readonly Regex BlockOpenRegex = new(
            @"^\s*(?:if\b.*\bthen\b\s*(?!.*\bend\s+if\b)|while\b|foreach\b|function\b|class\b)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex BlockDedenterRegex = new(
            @"^\s*(?:else\b|end\s+(?:if|while|foreach|function|class)\b)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex BlockCloseRegex = new(
            @"^\s*end\s+(?:if|while|foreach|function|class)\b",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // ==========================================
        // CONSTRUCTOR
        // ==========================================

        public ScriptEditor(
            IServiceProvider serviceProvider,
            Action<string> onError,
            string text) : base()
        {
            this.serviceProvider = serviceProvider;
            this.scriptService = serviceProvider.GetService<IScriptService>();
            this.OnError = onError;

            this.BorderStyle = BorderStyle.None;
            this.Font = new System.Drawing.Font(this.Font.FontFamily, 12);

            // Debounced syntax colouring.
            colorizeTimer.Tick += (s, e) =>
            {
                colorizeTimer.Stop();

                if (!isColorizing)
                    ColorizeCurrentLine();
            };

            this.ContextMenuStrip = new EditorContextMenu(this);

            if (string.IsNullOrEmpty(text))
            {
                InitialiseScript();
            }
            else
            {
                this.Text = text;
            }
            this.RefreshFunctionHighlightSet();
            ColorizeText();
        }

        // ==========================================
        // PUBLIC METHODS
        // ==========================================

        public void GotoFunctionAtCursor()
        {
            if (this.ScriptFunctions == null)
            {
                MessageBox.Show("There are no functions defined in this script");
                return;
            }
            var functionName = this.GetWordAtCaret();
            var function = this.ScriptFunctions.FirstOrDefault(x => x.Name == functionName);
            if (function == null)
            {
                MessageBox.Show($"Cannot find {functionName} in the current script");
                return;
            }
            this.GoToText($"function {functionName}");
        }

        private bool GoToText(string searchText, int startIndex = 0, bool selectMatch = true)
        {
            int index = this.Find(searchText, startIndex, RichTextBoxFinds.None);
            if (index < 0)
                return false;

            this.SelectionStart = index;
            this.SelectionLength = selectMatch ? searchText.Length : 0;
            this.ScrollToCaret();
            this.Focus();
            return true;
        }

        private string GetWordAtCaret()
        {

            int pos = Math.Clamp(this.SelectionStart, 0, this.Text.Length);

            // If the caret is right after a word (e.g., "hello| "), step back one char
            if (pos == this.Text.Length || !IsWordChar(this.Text[pos]))
            {
                if (pos > 0 && IsWordChar(this.Text[pos - 1]))
                    pos--;
                else
                    return string.Empty;
            }

            int start = pos;
            while (start > 0 && IsWordChar(this.Text[start - 1]))
                start--;

            int end = pos;
            while (end < this.Text.Length && IsWordChar(this.Text[end]))
                end++;

            return this.Text.Substring(start, end - start);
        }

        private static bool IsWordChar(char c) => char.IsLetterOrDigit(c) || c == '_';

        private void RefreshFunctionHighlightSet()
        {

            var allFunctions = Functions.GetFunctionNames();

            if (allFunctions.Count() > 0)
            {
                string pattern =
                    @"\b(" +
                    string.Join("|",
                        allFunctions
                            .OrderByDescending(x => x.Length)
                            .Select(Regex.Escape)) +
                    @")\b";

                knownCommandsRegex = new Regex(
                    pattern,
                    RegexOptions.IgnoreCase |
                    RegexOptions.Compiled |
                    RegexOptions.CultureInvariant);
            }
            else
            {
                knownCommandsRegex = null;
            }
        }

        public void LoadScriptText(string scriptContent)
        {
            colorizeTimer.Stop();

            this.RefreshFunctionHighlightSet();

            isColorizing = true;
            try
            {
                this.Text = scriptContent; // avoids a redundant timer tick before full colorize
            }
            finally
            {
                isColorizing = false;
            }

            ColorizeText();

        }

        public void NewScript()
        {
            colorizeTimer.Stop();

            this.Text = string.Empty;

            InitialiseScript();

            ColorizeText();
        }

        public void InsertText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return;

            this.SelectedText = text;

            this.Focus();

            // The TextChanged event will schedule colouring.
        }

        public void FormatScript()
        {
            if (string.IsNullOrEmpty(this.Text))
                return;

            colorizeTimer.Stop();

            int indentLevel = 0;
            string indentUnit = new string(' ', IndentSize);
            string[] lines = this.Lines;
            var formattedLines = new List<string>(lines.Length);

            foreach (string rawLine in lines)
            {
                string trimmed = rawLine.Trim();

                if (string.IsNullOrEmpty(trimmed))
                {
                    formattedLines.Add(string.Empty);
                    continue;
                }

                // Dedent closing/else keywords before placing the line.
                int lineIndentLevel = indentLevel;
                if (BlockDedenterRegex.IsMatch(trimmed))
                {
                    lineIndentLevel = Math.Max(0, indentLevel - 1);
                }

                string prefix = string.Concat(Enumerable.Repeat(indentUnit, lineIndentLevel));
                formattedLines.Add(prefix + trimmed);

                // Update depth for subsequent lines.
                if (BlockCloseRegex.IsMatch(trimmed))
                {
                    indentLevel = Math.Max(0, indentLevel - 1);
                }
                else if (BlockOpenRegex.IsMatch(trimmed))
                {
                    indentLevel++;
                }
            }

            string formattedText = string.Join(Environment.NewLine, formattedLines);

            if (this.Text != formattedText)
            {
                this.Text = formattedText;
            }

            ColorizeText();
        }

        // ==========================================
        // INITIALISE SCRIPT
        // ==========================================

        private void InitialiseScript()
        {
            this.Text =
                $"[Description(\"Description here\")]{Environment.NewLine}" +
                $"[Name(\"Name of the script here\")]{Environment.NewLine}" +
                $"// Define parameter - Name, Value, IsPersisted (i.e this parameter is save to disk){Environment.NewLine}" +
                $"// [Parameter(\"Parameter name\", true, false)]{Environment.NewLine}" +
                $"// import an existing script{Environment.NewLine}" +
                $"// [Import(\"script name\"]{Environment.NewLine}";
        }

        // ==========================================
        // LOAD COMMANDS
        // ==========================================

        // ==========================================
        // KEYBOARD
        // ==========================================

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);

            if (e.KeyChar == '\r' ||
                e.KeyChar == (char)Keys.Enter)
            {
                VerifyScript();

                IndentToPreviousLineFirstWord();
            }
        }

        // ==========================================
        // INDENTATION
        // ==========================================

        private void IndentToPreviousLineFirstWord()
        {
            int caretIndex = this.SelectionStart;

            int currentLineIndex =
                this.GetLineFromCharIndex(caretIndex);

            if (currentLineIndex <= 0)
                return;

            int previousLineIndex = currentLineIndex - 1;

            int prevLineStart =
                this.GetFirstCharIndexFromLine(previousLineIndex);

            int currentLineStart =
                this.GetFirstCharIndexFromLine(currentLineIndex);

            if (prevLineStart < 0 || currentLineStart < 0)
                return;

            string previousLine = this.Lines[previousLineIndex];

            int indent =
                previousLine.Length -
                previousLine.TrimStart(' ').Length;

            if (indent == 0)
                return;

            string currentLine = this.Lines[currentLineIndex];

            int currentIndent =
                currentLine.Length -
                currentLine.TrimStart(' ').Length;

            if (currentIndent >= indent)
                return;

            int spacesToAdd = indent - currentIndent;

            this.Select(currentLineStart, 0);

            this.SelectedText = new string(' ', spacesToAdd);
        }

        // ==========================================
        // SCRIPT VALIDATION
        // ==========================================

        private void VerifyScript()
        {
            var lexParser = new LexParser();

            var tokens = lexParser.Parse(this.Text);

            var macroParser = new MacroParser(tokens);

            try
            {
                var metaData = this.scriptService.GetScriptFromText(this.Text, (err) =>
                {
                    if (err.StartsWith("Line "))
                    {
                        var lineNoStr = err.Split(",")?.Take(1)?.First()?.Split(" ")[1];
                        if (!string.IsNullOrEmpty(lineNoStr))
                        {
                            if (int.TryParse(lineNoStr, out var lineNo))
                            {
                                this.GoToLine(lineNo);
                            }
                        }
                    }
                    OnError?.Invoke(err);

                });
                this.ScriptFunctions = metaData?.GetScriptFunctions();
            }
            catch (Exception ex)
            {
                OnError?.Invoke(ex.Message);
            }
        }

        public bool GoToLine(int lineNumber, bool oneBased = true, bool selectLine = false)
        {


            int lineIndex = oneBased ? lineNumber - 1 : lineNumber;
            if (lineIndex < 0 || lineIndex >= this.Lines.Length)
                return false;

            int charIndex = this.GetFirstCharIndexFromLine(lineIndex);
            if (charIndex < 0)
                return false;

            this.SelectionStart = charIndex;
            this.SelectionLength = selectLine ? this.Lines[lineIndex].Length : 0;
            this.ScrollToCaret();
            this.Focus();
            return true;
        }

        // ==========================================
        // TEXT CHANGED
        // ==========================================

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);

            OnError?.Invoke(string.Empty);

            if (isColorizing)
                return;

            // Wait until the user pauses typing.
            colorizeTimer.Stop();
            colorizeTimer.Start();
        }

        // ==========================================
        // FULL DOCUMENT COLOURING
        // Used when loading/replacing a complete script.
        // ==========================================

        private void ColorizeText()
        {
            if (isColorizing || this.TextLength == 0)
                return;

            colorizeTimer.Stop();

            SuspendLayout();

            int originalStart = this.SelectionStart;
            int originalLength = this.SelectionLength;

            POINT originalScroll = GetEditorScrollPosition();

            Color originalInsertionColor = this.SelectionColor;

            bool redrawDisabled = false;

            isColorizing = true;

            try
            {
                if (this.IsHandleCreated)
                {
                    SendMessage(
                        this.Handle,
                        WM_SETREDRAW,
                        IntPtr.Zero,
                        IntPtr.Zero);

                    redrawDisabled = true;
                }

                string text = this.Text;

                // Reset the document to the default colour.
                this.SelectAll();
                this.SelectionColor = DefaultTextColor;

                var protectedSpans =
                    new List<(int Start, int End)>();

                // 1. Doc Comments
                foreach (Match match in DocCommentRegex.Matches(text))
                {
                    ApplyColor(match.Index, match.Length, DocCommentColor);
                    protectedSpans.Add((match.Index, match.Index + match.Length));
                }

                // 1.5 Regular Comments
                foreach (Match match in CommentRegex.Matches(text))
                {
                    if (!IsInsideSpan(match.Index, protectedSpans))
                    {
                        ApplyColor(match.Index, match.Length, CommentColor);
                        protectedSpans.Add((match.Index, match.Index + match.Length));
                    }
                }

                // 2. Strings
                foreach (Match match in StringLiteralRegex.Matches(text))
                {
                    if (!IsInsideSpan(match.Index, protectedSpans))
                    {
                        ApplyColor(
                            match.Index,
                            match.Length,
                            StringColor);

                        protectedSpans.Add((
                            match.Index,
                            match.Index + match.Length));
                    }
                }

                // 3. Keywords
                foreach (Match match in KeywordRegex.Matches(text))
                {
                    if (!IsInsideSpan(match.Index, protectedSpans))
                    {
                        ApplyColor(
                            match.Index,
                            match.Length,
                            KeywordColor);
                    }
                }

                // 4. Function calls
                foreach (Match match in FunctionCallRegex.Matches(text))
                {
                    Group nameGroup = match.Groups[1];

                    if (IsInsideSpan(nameGroup.Index, protectedSpans) ||
                        Keywords.Contains(nameGroup.Value))
                    {
                        continue;
                    }

                    if (ScriptCommands.Count == 0 ||
                        ScriptCommands.Contains(nameGroup.Value))
                    {
                        ApplyColor(
                            nameGroup.Index,
                            nameGroup.Length,
                            FunctionColor);
                    }
                }

                // 5. Function declaration keyword
                foreach (Match match in FunctionKeywordRegex.Matches(text))
                {
                    if (!IsInsideSpan(match.Index, protectedSpans))
                    {
                        ApplyColor(
                            match.Index,
                            match.Length,
                            FunctionColor);
                    }
                }

                // 6. Known commands, including calls without parentheses.
                if (knownCommandsRegex != null)
                {
                    foreach (Match match in knownCommandsRegex.Matches(text))
                    {
                        if (!IsInsideSpan(match.Index, protectedSpans) &&
                            !Keywords.Contains(match.Value))
                        {
                            ApplyColor(
                                match.Index,
                                match.Length,
                                FunctionColor);
                        }
                    }
                }

                // 7. Class and property declarations.
                ColorizeClassAndPropertyDeclarations(
                    text,
                    0,
                    protectedSpans);
            }
            finally
            {
                RestoreSelection(
                    originalStart,
                    originalLength,
                    originalInsertionColor);

                if (redrawDisabled)
                {
                    SendMessage(
                        this.Handle,
                        WM_SETREDRAW,
                        new IntPtr(1),
                        IntPtr.Zero);

                    SetEditorScrollPosition(originalScroll);

                    Invalidate();
                }

                isColorizing = false;

                ResumeLayout(true);
            }
        }

        // ==========================================
        // CURRENT LINE COLOURING
        // ==========================================

        private void ColorizeCurrentLine()
        {
            if (isColorizing || this.TextLength == 0)
                return;

            int originalStart = this.SelectionStart;
            int originalLength = this.SelectionLength;

            POINT originalScroll = GetEditorScrollPosition();

            Color originalInsertionColor = this.SelectionColor;

            int caretIndex = Math.Min(
                this.SelectionStart,
                Math.Max(0, this.TextLength - 1));

            int lineIndex = this.GetLineFromCharIndex(caretIndex);

            int lineStart =
                this.GetFirstCharIndexFromLine(lineIndex);

            if (lineStart < 0)
                return;

            // Find the end of the current line without retrieving
            // the entire document.
            int nextLineStart =
                this.GetFirstCharIndexFromLine(lineIndex + 1);

            if (nextLineStart < 0 ||
                nextLineStart < lineStart)
            {
                nextLineStart = this.TextLength;
            }

            string rawSlice = GetTextRange(
                lineStart,
                nextLineStart - lineStart);

            string lineText = rawSlice.TrimEnd('\r', '\n');

            int lineLength = lineText.Length;

            bool redrawDisabled = false;

            isColorizing = true;

            try
            {
                if (this.IsHandleCreated)
                {
                    SendMessage(
                        this.Handle,
                        WM_SETREDRAW,
                        IntPtr.Zero,
                        IntPtr.Zero);

                    redrawDisabled = true;
                }

                // Reset only the current line.
                if (lineLength > 0)
                {
                    ApplyColor(
                        lineStart,
                        lineLength,
                        DefaultTextColor);
                }

                var protectedSpans =
                    new List<(int Start, int End)>();

                // 1. Doc Comments
                foreach (Match match in DocCommentRegex.Matches(lineText))
                {
                    int absStart = lineStart + match.Index;
                    ApplyColor(absStart, match.Length, DocCommentColor);
                    protectedSpans.Add((absStart, absStart + match.Length));
                }

                // 1.5 Regular Comments
                foreach (Match match in CommentRegex.Matches(lineText))
                {
                    int absStart = lineStart + match.Index;
                    if (!IsInsideSpan(absStart, protectedSpans))
                    {
                        ApplyColor(absStart, match.Length, CommentColor);
                        protectedSpans.Add((absStart, absStart + match.Length));
                    }
                }

                // 2. Strings
                foreach (Match match in StringLiteralRegex.Matches(lineText))
                {
                    int absStart = lineStart + match.Index;

                    if (!IsInsideSpan(absStart, protectedSpans))
                    {
                        ApplyColor(
                            absStart,
                            match.Length,
                            StringColor);

                        protectedSpans.Add((
                            absStart,
                            absStart + match.Length));
                    }
                }

                // 3. Keywords
                foreach (Match match in KeywordRegex.Matches(lineText))
                {
                    int absStart = lineStart + match.Index;

                    if (!IsInsideSpan(absStart, protectedSpans))
                    {
                        ApplyColor(
                            absStart,
                            match.Length,
                            KeywordColor);
                    }
                }

                // 4. Function calls
                foreach (Match match in FunctionCallRegex.Matches(lineText))
                {
                    Group nameGroup = match.Groups[1];

                    int absStart =
                        lineStart + nameGroup.Index;

                    if (IsInsideSpan(absStart, protectedSpans) ||
                        Keywords.Contains(nameGroup.Value))
                    {
                        continue;
                    }

                    if (ScriptCommands.Count == 0 ||
                        ScriptCommands.Contains(nameGroup.Value))
                    {
                        ApplyColor(
                            absStart,
                            nameGroup.Length,
                            FunctionColor);
                    }
                }

                // 5. Function declaration keyword
                foreach (Match match in FunctionKeywordRegex.Matches(lineText))
                {
                    int absStart = lineStart + match.Index;

                    if (!IsInsideSpan(absStart, protectedSpans))
                    {
                        ApplyColor(
                            absStart,
                            match.Length,
                            FunctionColor);
                    }
                }

                // 6. Known commands
                if (knownCommandsRegex != null)
                {
                    foreach (Match match in knownCommandsRegex.Matches(lineText))
                    {
                        int absStart = lineStart + match.Index;

                        if (!IsInsideSpan(absStart, protectedSpans) &&
                            !Keywords.Contains(match.Value))
                        {
                            ApplyColor(
                                absStart,
                                match.Length,
                                FunctionColor);
                        }
                    }
                }

                // 7. Class and property declarations.
                ColorizeClassAndPropertyDeclarations(
                    lineText,
                    lineStart,
                    protectedSpans);
            }
            finally
            {
                RestoreSelection(
                    originalStart,
                    originalLength,
                    originalInsertionColor);

                if (redrawDisabled)
                {
                    SendMessage(
                        this.Handle,
                        WM_SETREDRAW,
                        new IntPtr(1),
                        IntPtr.Zero);

                    SetEditorScrollPosition(originalScroll);

                    Invalidate();
                }

                isColorizing = false;
            }
        }

        // ==========================================
        // NATIVE TEXT RANGE RETRIEVAL
        // ==========================================

        private string GetTextRange(int start, int length)
        {
            if (length <= 0 || !this.IsHandleCreated)
                return string.Empty;

            IntPtr buffer = IntPtr.Zero;
            IntPtr rangePointer = IntPtr.Zero;

            try
            {
                buffer = Marshal.AllocHGlobal(
                    (length + 1) * sizeof(char));

                rangePointer = Marshal.AllocHGlobal(
                    Marshal.SizeOf<TEXTRANGE>());

                var range = new TEXTRANGE
                {
                    chrg = new CHARRANGE
                    {
                        cpMin = start,
                        cpMax = start + length
                    },
                    lpstrText = buffer
                };

                Marshal.StructureToPtr(
                    range,
                    rangePointer,
                    false);

                IntPtr copied = SendMessage(
                    this.Handle,
                    EM_GETTEXTRANGE,
                    IntPtr.Zero,
                    rangePointer);

                int charsCopied = Math.Min(
                    length,
                    Math.Max(0, copied.ToInt32()));

                return Marshal.PtrToStringUni(
                    buffer,
                    charsCopied) ?? string.Empty;
            }
            finally
            {
                if (buffer != IntPtr.Zero)
                    Marshal.FreeHGlobal(buffer);

                if (rangePointer != IntPtr.Zero)
                    Marshal.FreeHGlobal(rangePointer);
            }
        }

        // ==========================================
        // RESTORE SELECTION
        // ==========================================

        private void RestoreSelection(
            int originalStart,
            int originalLength,
            Color originalInsertionColor)
        {
            int safeStart = Math.Min(
                originalStart,
                this.TextLength);

            int safeLength = Math.Min(
                originalLength,
                Math.Max(0, this.TextLength - safeStart));

            this.Select(safeStart, safeLength);

            if (safeLength == 0)
            {
                this.SelectionColor = originalInsertionColor;
            }
        }

        // ==========================================
        // APPLY COLOUR
        // ==========================================

        private void ApplyColor(
            int start,
            int length,
            Color color)
        {
            if (start < 0 ||
                length <= 0 ||
                start + length > this.TextLength)
            {
                return;
            }

            this.SelectionStart = start;
            this.SelectionLength = length;
            this.SelectionColor = color;
        }

        // ==========================================
        // CLASS / PROPERTY DECLARATION COLOURING
        // ==========================================

        private void ColorizeClassAndPropertyDeclarations(
            string text,
            int absoluteOffset,
            List<(int Start, int End)> protectedSpans)
        {
            foreach (Match match in ClassDeclarationRegex.Matches(text))
            {
                int keywordStart = absoluteOffset + match.Index;
                int nameStart = absoluteOffset + match.Groups[1].Index;

                if (IsInsideSpan(keywordStart, protectedSpans) ||
                    IsInsideSpan(nameStart, protectedSpans))
                {
                    continue;
                }

                // Colour both the "class" keyword and its declared name.
                ApplyColor(keywordStart, "class".Length, ClassColor);
                ApplyColor(nameStart, match.Groups[1].Length, ClassColor);
            }

            foreach (Match match in PropertyDeclarationRegex.Matches(text))
            {
                int keywordStart = absoluteOffset + match.Index;
                int nameStart = absoluteOffset + match.Groups[1].Index;

                if (IsInsideSpan(keywordStart, protectedSpans) ||
                    IsInsideSpan(nameStart, protectedSpans))
                {
                    continue;
                }

                // Colour both the "property" keyword and its declared name.
                ApplyColor(keywordStart, "property".Length, PropertyColor);
                ApplyColor(nameStart, match.Groups[1].Length, PropertyColor);
            }
        }

        // ==========================================
        // PROTECTED SPANS
        // ==========================================

        private static bool IsInsideSpan(
            int index,
            List<(int Start, int End)> spans)
        {
            foreach (var span in spans)
            {
                if (index >= span.Start &&
                    index < span.End)
                {
                    return true;
                }
            }

            return false;
        }

        // ==========================================
        // SCROLL POSITION
        // ==========================================

        private POINT GetEditorScrollPosition()
        {
            POINT point = new POINT();

            if (this.IsHandleCreated)
            {
                SendMessage(
                    this.Handle,
                    EM_GETSCROLLPOS,
                    IntPtr.Zero,
                    ref point);
            }

            return point;
        }

        private void SetEditorScrollPosition(POINT point)
        {
            if (this.IsHandleCreated)
            {
                SendMessage(
                    this.Handle,
                    EM_SETSCROLLPOS,
                    IntPtr.Zero,
                    ref point);
            }
        }

        // ==========================================
        // DISPOSE
        // ==========================================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                colorizeTimer.Stop();
                colorizeTimer.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
