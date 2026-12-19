using System;
using System.Collections;
using System.Collections.Generic;
using MEC;
using UnityEngine;


namespace Barliesque.Utils
{

	static public class MonoBehaviourExtensions
	{
		public delegate void Callback(float t);

		static public CoroutineHandle Play(this MonoBehaviour owner, float duration, Callback callback) => Play(owner, duration, true, callback);
		static public CoroutineHandle Play(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback callback)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, true));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, true).CancelWith(owner));
		}

		static public CoroutineHandle PlayUnscaled(this MonoBehaviour owner, float duration, Callback callback) => PlayUnscaled(owner, duration, true, callback);
		static public CoroutineHandle PlayUnscaled(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback callback)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, false));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, false).CancelWith(owner));
		}

		static private IEnumerator<float> _PlayFunction(float duration, Callback callback, bool scaledTime)
		{
			var timer = 0f;
			do
			{
				timer += scaledTime ? Time.deltaTime : Time.unscaledDeltaTime;
				callback(Mathf.Clamp01(timer / duration));
				yield return Timing.WaitForOneFrame;
			} while (timer < duration);
		}
		

		public delegate void Callback<T>(float t, T value);

		static public CoroutineHandle Play<T>(this MonoBehaviour owner, float duration, Callback<T> callback, T value) => Play(owner, duration, true, callback, value);
		static public CoroutineHandle Play<T>(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback<T> callback, T value)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, value, true));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, value, true).CancelWith(owner));
		}

		static public CoroutineHandle PlayUnscaled<T>(this MonoBehaviour owner, float duration, Callback<T> callback, T value) => PlayUnscaled(owner, duration, true, callback, value);
		static public CoroutineHandle PlayUnscaled<T>(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback<T> callback, T value)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, value, false));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, value, false).CancelWith(owner));
		}

		static private IEnumerator<float> _PlayFunction<T>(float duration, Callback<T> callback, T value, bool scaledTime)
		{
			var timer = 0f;
			do
			{
				timer += scaledTime ? Time.deltaTime : Time.unscaledDeltaTime;
				callback(Mathf.Clamp01(timer / duration), value);
				yield return Timing.WaitForOneFrame;
			} while (timer < duration);
		}
		
		
		public delegate void Callback<in T, in U>(float t, T value1, U value2);

		static public CoroutineHandle Play<T, U>(this MonoBehaviour owner, float duration, Callback<T, U> callback, T value1, U value2) => Play(owner, duration, true, callback, value1, value2);
		static public CoroutineHandle Play<T,U>(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback<T,U> callback, T value1, U value2)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, true));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, true).CancelWith(owner));
		}
		
		static public CoroutineHandle PlayUnscaled<T,U>(this MonoBehaviour owner, float duration, Callback<T,U> callback, T value1, U value2) => PlayUnscaled(owner, duration, true, callback, value1, value2);
		static public CoroutineHandle PlayUnscaled<T,U>(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback<T,U> callback, T value1, U value2)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, false));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, false).CancelWith(owner));
		}

		static private IEnumerator<float> _PlayFunction<T,U>(float duration, Callback<T,U> callback, T value1, U value2, bool scaledTime)
		{
			var timer = 0f;
			do
			{
				timer += scaledTime ? Time.deltaTime : Time.unscaledDeltaTime;
				callback(Mathf.Clamp01(timer / duration), value1, value2);
				yield return Timing.WaitForOneFrame;
			} while (timer < duration);
		}
		
		
		public delegate void Callback<in T, in U, in V>(float t, T value1, U value2, V value3);

		static public CoroutineHandle Play<T,U,V>(this MonoBehaviour owner, float duration, Callback<T,U,V> callback, T value1, U value2, V value3) => Play(owner, duration, true, callback, value1, value2, value3);
		static public CoroutineHandle Play<T,U,V>(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback<T,U,V> callback, T value1, U value2, V value3)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, true));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, true).CancelWith(owner));
		}
		
		static public CoroutineHandle PlayUnscaled<T,U,V>(this MonoBehaviour owner, float duration, Callback<T,U,V> callback, T value1, U value2, V value3) => PlayUnscaled(owner, duration, true, callback, value1, value2, value3);
		static public CoroutineHandle PlayUnscaled<T,U,V>(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback<T,U,V> callback, T value1, U value2, V value3)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, false));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, false).CancelWith(owner));
		}

		static private IEnumerator<float> _PlayFunction<T,U,V>(float duration, Callback<T,U,V> callback, T value1, U value2, V value3, bool scaledTime)
		{
			var timer = 0f;
			do
			{
				timer += scaledTime ? Time.deltaTime : Time.unscaledDeltaTime;
				callback(Mathf.Clamp01(timer / duration), value1, value2, value3);
				yield return Timing.WaitForOneFrame;
			} while (timer < duration);
		}	
		
		
		
		public delegate void Callback<in T, in U, in V, in W>(float t, T value1, U value2, V value3, W value4);

		static public CoroutineHandle Play<T,U,V,W>(this MonoBehaviour owner, float duration, Callback<T,U,V,W> callback, T value1, U value2, V value3, W value4) => Play(owner, duration, true, callback, value1, value2, value3, value4);
		static public CoroutineHandle Play<T,U,V,W>(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback<T,U,V,W> callback, T value1, U value2, V value3, W value4)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, true));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, true).CancelWith(owner));
		}
		
		static public CoroutineHandle PlayUnscaled<T,U,V,W>(this MonoBehaviour owner, float duration, Callback<T,U,V,W> callback, T value1, U value2, V value3, W value4) => PlayUnscaled(owner, duration, true, callback, value1, value2, value3, value4);
		static public CoroutineHandle PlayUnscaled<T,U,V,W>(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback<T,U,V,W> callback, T value1, U value2, V value3, W value4)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, false));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, false).CancelWith(owner));
		}

		static private IEnumerator<float> _PlayFunction<T,U,V,W>(float duration, Callback<T,U,V,W> callback, T value1, U value2, V value3, W value4, bool scaledTime)
		{
			var timer = 0f;
			do
			{
				timer += scaledTime ? Time.deltaTime : Time.unscaledDeltaTime;
				callback(Mathf.Clamp01(timer / duration), value1, value2, value3, value4);
				yield return Timing.WaitForOneFrame;
			} while (timer < duration);
		}
		

		
		public delegate void Callback<in T, in U, in V, in W, in X>(float t, T value1, U value2, V value3, W value4, X value5);

		static public CoroutineHandle Play<T,U,V,W,X>(this MonoBehaviour owner, float duration, Callback<T,U,V,W,X> callback, T value1, U value2, V value3, W value4, X value5) => Play(owner, duration, true, callback, value1, value2, value3, value4, value5);
		static public CoroutineHandle Play<T,U,V,W,X>(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback<T,U,V,W,X> callback, T value1, U value2, V value3, W value4, X value5)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, value5, true));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, value5, true).CancelWith(owner));
		}
		
		static public CoroutineHandle PlayUnscaled<T,U,V,W,X>(this MonoBehaviour owner, float duration, Callback<T,U,V,W,X> callback, T value1, U value2, V value3, W value4, X value5) => PlayUnscaled(owner, duration, true, callback, value1, value2, value3, value4, value5);
		static public CoroutineHandle PlayUnscaled<T,U,V,W,X>(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback<T,U,V,W,X> callback, T value1, U value2, V value3, W value4, X value5)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, value5, false));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, value5, false).CancelWith(owner));
		}

		static private IEnumerator<float> _PlayFunction<T,U,V,W,X>(float duration, Callback<T,U,V,W,X> callback, T value1, U value2, V value3, W value4, X value5, bool scaledTime)
		{
			var timer = 0f;
			do
			{
				timer += scaledTime ? Time.deltaTime : Time.unscaledDeltaTime;
				callback(Mathf.Clamp01(timer / duration), value1, value2, value3, value4, value5);
				yield return Timing.WaitForOneFrame;
			} while (timer < duration);
		}
		

		
		public delegate void Callback<in T, in U, in V, in W, in X, in Y>(float t, T value1, U value2, V value3, W value4, X value5, Y value6);

		static public CoroutineHandle Play<T,U,V,W,X,Y>(this MonoBehaviour owner, float duration, Callback<T,U,V,W,X,Y> callback, T value1, U value2, V value3, W value4, X value5, Y value6) => Play(owner, duration, true, callback, value1, value2, value3, value4, value5, value6);
		static public CoroutineHandle Play<T,U,V,W,X,Y>(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback<T,U,V,W,X,Y> callback, T value1, U value2, V value3, W value4, X value5, Y value6)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, value5, value6, true));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, value5, value6, true).CancelWith(owner));
		}
		
		static public CoroutineHandle PlayUnscaled<T,U,V,W,X,Y>(this MonoBehaviour owner, float duration, Callback<T,U,V,W,X,Y> callback, T value1, U value2, V value3, W value4, X value5, Y value6) => PlayUnscaled(owner, duration, true, callback, value1, value2, value3, value4, value5, value6);
		static public CoroutineHandle PlayUnscaled<T,U,V,W,X,Y>(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback<T,U,V,W,X,Y> callback, T value1, U value2, V value3, W value4, X value5, Y value6)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, value5, value6, false));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, value5, value6, false).CancelWith(owner));
		}

		static private IEnumerator<float> _PlayFunction<T,U,V,W,X,Y>(float duration, Callback<T,U,V,W,X,Y> callback, T value1, U value2, V value3, W value4, X value5, Y value6, bool scaledTime)
		{
			var timer = 0f;
			do
			{
				timer += scaledTime ? Time.deltaTime : Time.unscaledDeltaTime;
				callback(Mathf.Clamp01(timer / duration), value1, value2, value3, value4, value5, value6);
				yield return Timing.WaitForOneFrame;
			} while (timer < duration);
		}		

		
		
		public delegate void Callback<in T, in U, in V, in W, in X, in Y, in Z>(float t, T value1, U value2, V value3, W value4, X value5, Y value6, Z value7);

		static public CoroutineHandle Play<T,U,V,W,X,Y,Z>(this MonoBehaviour owner, float duration, Callback<T,U,V,W,X,Y,Z> callback, T value1, U value2, V value3, W value4, X value5, Y value6, Z value7) => Play(owner, duration, true, callback, value1, value2, value3, value4, value5, value6, value7);
		static public CoroutineHandle Play<T,U,V,W,X,Y,Z>(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback<T,U,V,W,X,Y,Z> callback, T value1, U value2, V value3, W value4, X value5, Y value6, Z value7)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, value5, value6, value7, true));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, value5, value6, value7, true).CancelWith(owner));
		}
		
		static public CoroutineHandle PlayUnscaled<T,U,V,W,X,Y,Z>(this MonoBehaviour owner, float duration, Callback<T,U,V,W,X,Y,Z> callback, T value1, U value2, V value3, W value4, X value5, Y value6, Z value7) => PlayUnscaled(owner, duration, true, callback, value1, value2, value3, value4, value5, value6, value7);
		static public CoroutineHandle PlayUnscaled<T,U,V,W,X,Y,Z>(this MonoBehaviour owner, float duration, bool cancelOnDisable, Callback<T,U,V,W,X,Y,Z> callback, T value1, U value2, V value3, W value4, X value5, Y value6, Z value7)
		{
			if (!cancelOnDisable) return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, value5, value6, value7, false));
			if (!owner.isActiveAndEnabled) return new CoroutineHandle();
			return Timing.RunCoroutine(_PlayFunction(duration, callback, value1, value2, value3, value4, value5, value6, value7, false).CancelWith(owner));
		}

		static private IEnumerator<float> _PlayFunction<T,U,V,W,X,Y,Z>(float duration, Callback<T,U,V,W,X,Y,Z> callback, T value1, U value2, V value3, W value4, X value5, Y value6, Z value7, bool scaledTime)
		{
			var timer = 0f;
			do
			{
				timer += scaledTime ? Time.deltaTime : Time.unscaledDeltaTime;
				callback(Mathf.Clamp01(timer / duration), value1, value2, value3, value4, value5, value6, value7);
				yield return Timing.WaitForOneFrame;
			} while (timer < duration);
		}
		

		/// <summary>
		/// Invoke an action after a specified number of frames.  (Default: 1 frame)
		/// </summary>
		/// <param name="owner"></param>
		/// <param name="action"></param>
		/// <param name="frames"></param>
		/// <returns></returns>
		static public CoroutineHandle DoAfter(this MonoBehaviour owner, Action action, int frames = 1)
		{
			return Timing.RunCoroutine(DoAfterFrames(frames, action).CancelWith(owner));
		}

		/// <summary>
		/// Invoke an action after a specified duration in seconds.
		/// </summary>
		/// <param name="owner"></param>
		/// <param name="action"></param>
		/// <param name="seconds"></param>
		/// <param name="scaled"></param>
		/// <returns></returns>
		static public CoroutineHandle DoAfter(this MonoBehaviour owner, Action action, float seconds, bool scaled = true)
		{
			return Timing.RunCoroutine(DoAfterSeconds(seconds, scaled, action).CancelWith(owner));
		}

		static private IEnumerator<float> DoAfterSeconds(float seconds, bool scaled, Action action)
		{
			while (seconds > 0f)
			{
				yield return Timing.WaitForOneFrame;
				seconds -= scaled ? Time.deltaTime : Time.unscaledDeltaTime;
			}
			action.Invoke();
		}

		static private IEnumerator<float> DoAfterFrames(int frames, Action action)
		{
			while (frames > 0)
			{
				yield return Timing.WaitForOneFrame;
				--frames;
			}
			action.Invoke();
		}


		/// <summary>
		/// Perform an action in the LateUpdate phase
		/// </summary>
		/// <param name="owner"></param>
		/// <param name="action"></param>
		/// <returns></returns>
		static public Coroutine DoAtEndOfFrame(this MonoBehaviour owner, Action action)
		{
			return owner.StartCoroutine(DoInLateUpdate(action));
		}

		static private IEnumerator DoInLateUpdate(Action action)
		{
			yield return new WaitForEndOfFrame();
			action.Invoke();
		}
		
	}

}