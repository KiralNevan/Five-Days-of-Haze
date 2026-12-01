using System;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Interaction;
using UnityEngine;

namespace FiveDaysOfHaze.Phone
{
    public sealed class PhoneDeskController : MonoBehaviour
    {
        private PhoneSystem _phone;

        public PhoneSystem Phone => _phone;

        public PhoneCallDefinition Active => _phone != null ? _phone.Active : null;

        public void Initialize(EventBus bus, PhoneSystem phone)
        {
            if (bus == null)
            {
                throw new ArgumentNullException(nameof(bus));
            }

            _phone = phone ?? throw new ArgumentNullException(nameof(phone));
            bus.Subscribe<ItemInspected>(OnItemInspected);
        }

        public void Answer()
        {
            _phone?.Answer();
        }

        public CallResult Choose(string choiceId)
        {
            if (_phone == null)
            {
                throw new InvalidOperationException("PhoneDeskController is not initialized.");
            }

            return _phone.Choose(choiceId);
        }

        private void Update()
        {
            if (Time.timeScale <= 0f)
            {
                return;
            }

            _phone?.Tick();
        }

        private void OnItemInspected(ItemInspected evt)
        {
            if (_phone == null)
            {
                return;
            }

            if (evt.ItemId == DeskItemId.Telepon)
            {
                _phone.Answer();
            }
        }
    }
}
