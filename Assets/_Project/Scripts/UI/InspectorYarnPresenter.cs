using System;
using System.Collections.Generic;
using System.Threading;
using FiveDaysOfHaze.Investigation;
using Yarn.Unity;

namespace FiveDaysOfHaze.UI
{
    public sealed class InspectorYarnPresenter : DialoguePresenterBase
    {
        private const string AnswerMetadataPrefix = "answer:";
        private const string QuestionMetadata = "question";

        private readonly List<DialogueOption> _options = new List<DialogueOption>();

        private InspectorView _view;
        private InvestigationDefinition _definition;
        private YarnTaskCompletionSource<DialogueOption> _selection;
        private YarnTaskCompletionSource<bool> _continue;
        private string _phase;
        private string _line;
        private int _index;
        private int _total;

        public bool IsAwaitingChoice => _selection != null;

        public bool IsAwaitingContinue => _continue != null;

        public void Bind(InspectorView view, InvestigationDefinition definition)
        {
            _view = view;
            _definition = definition;
        }

        public void SetQuestion(int index, int total)
        {
            _index = index;
            _total = total;
        }

        public void SetPhase(string phase)
        {
            _phase = phase;
        }

        public override async YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken cancellationToken)
        {
            var text = line != null ? line.Text.Text : string.Empty;
            if (HasMetadata(line, QuestionMetadata))
            {
                _line = text;
                return;
            }

            if (_view != null)
            {
                _view.BeginNarration(_definition, _phase);
                _view.ShowNarrationLine(text);
            }

            var completion = new YarnTaskCompletionSource<bool>();
            _continue = completion;

            using var registration = cancellationToken.NextContentToken.Register(() => completion.TrySetResult(false));
            await completion.Task;

            if (ReferenceEquals(_continue, completion))
            {
                _continue = null;
            }
        }

        public override async YarnTask<DialogueOption> RunOptionsAsync(DialogueOption[] dialogueOptions, LineCancellationToken cancellationToken)
        {
            _options.Clear();

            var presentation = new List<InspectorOption>();
            if (dialogueOptions != null)
            {
                for (var i = 0; i < dialogueOptions.Length; i++)
                {
                    var option = dialogueOptions[i];
                    if (option == null)
                    {
                        continue;
                    }

                    _options.Add(option);
                    presentation.Add(new InspectorOption(GetAnswerId(option), option.Line.Text.Text));
                }
            }

            if (_view != null)
            {
                _view.BeginDialogue(_definition, _index, _total);
                _view.ShowDialogueLine(_line);
                _view.ShowOptions(presentation);
            }

            _line = null;

            var completion = new YarnTaskCompletionSource<DialogueOption>();
            _selection = completion;

            using var registration = cancellationToken.NextContentToken.Register(() => completion.TrySetResult(null));
            var selected = await completion.Task;

            if (ReferenceEquals(_selection, completion))
            {
                _selection = null;
            }

            _options.Clear();
            return selected;
        }

        public bool TrySelect(string answerId)
        {
            var completion = _selection;
            if (completion == null || string.IsNullOrEmpty(answerId))
            {
                return false;
            }

            DialogueOption match = null;
            for (var i = 0; i < _options.Count; i++)
            {
                var option = _options[i];
                if (option != null && string.Equals(GetAnswerId(option), answerId, StringComparison.Ordinal))
                {
                    match = option;
                    break;
                }
            }

            if (match == null)
            {
                return false;
            }

            _selection = null;
            return completion.TrySetResult(match);
        }

        public bool TryContinue()
        {
            var completion = _continue;
            if (completion == null)
            {
                return false;
            }

            _continue = null;
            return completion.TrySetResult(true);
        }

        private static bool HasMetadata(LocalizedLine line, string key)
        {
            var metadata = line != null ? line.Metadata : null;
            if (metadata == null)
            {
                return false;
            }

            for (var i = 0; i < metadata.Length; i++)
            {
                if (string.Equals(metadata[i], key, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static string GetAnswerId(DialogueOption option)
        {
            var metadata = option.Line.Metadata;
            if (metadata == null)
            {
                return string.Empty;
            }

            for (var i = 0; i < metadata.Length; i++)
            {
                var entry = metadata[i];
                if (entry != null && entry.StartsWith(AnswerMetadataPrefix, StringComparison.Ordinal))
                {
                    return entry.Substring(AnswerMetadataPrefix.Length).Trim();
                }
            }

            return string.Empty;
        }
    }
}
