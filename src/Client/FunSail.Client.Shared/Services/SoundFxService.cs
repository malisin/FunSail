using System.Threading.Tasks;
using Microsoft.JSInterop;

namespace FunSail.Client.Shared.Services
{
    public class SoundFxService
    {
        private readonly IJSRuntime _js;
        private readonly UserStateStore _stateStore;

        public SoundFxService(IJSRuntime js, UserStateStore stateStore)
        {
            _js = js;
            _stateStore = stateStore;
        }

        public async Task PlayClickAsync()
        {
            if (!_stateStore.SoundEnabled) return;
            await SafeInvokeAsync("funSailFx.playClick");
        }

        public async Task PlayCorrectAsync()
        {
            if (!_stateStore.SoundEnabled) return;
            await SafeInvokeAsync("funSailFx.playCorrect");
        }

        public async Task PlayWrongAsync()
        {
            if (!_stateStore.SoundEnabled) return;
            await SafeInvokeAsync("funSailFx.playWrong");
        }

        public async Task PlayVictoryAsync()
        {
            if (!_stateStore.SoundEnabled) return;
            await SafeInvokeAsync("funSailFx.playVictory");
        }

        public async Task PlaySplashAsync()
        {
            if (!_stateStore.SoundEnabled) return;
            await SafeInvokeAsync("funSailFx.playSplash");
        }

        private async Task SafeInvokeAsync(string identifier)
        {
            try
            {
                await _js.InvokeVoidAsync(identifier);
            }
            catch
            {
                // Ignore JS interop errors during prerendering or unsupported hosts
            }
        }
    }
}
