using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GorillaNetworking;
using PlayFab;
using PlayFab.ClientModels;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class CosmeticsController : MonoBehaviour
{
	public enum PurchaseItemStages
	{
		Start = 0,
		CheckoutButtonPressed = 1,
		ItemSelected = 2,
		ItemOwned = 3,
		FinalPurchaseAcknowledgement = 4,
		Buying = 5,
		Success = 6,
		Failure = 7
	}

	[Serializable]
	public struct Wardrobe
	{
		public WardrobeItemButton[] wardrobeItemButtons;

		public HeadModel selfDoll;
	}

	public enum ATMStages
	{
		Unavailable = 0,
		Begin = 1,
		Menu = 2,
		Balance = 3,
		Choose = 4,
		Confirm = 5,
		Purchasing = 6,
		Success = 7,
		Failure = 8
	}

	[Serializable]
	public struct CosmeticSet
	{
		public CosmeticItem hat;

		public CosmeticItem badge;

		public CosmeticItem face;
	}

	[Serializable]
	public struct CosmeticItem
	{
		public string itemName;

		public string itemSlot;

		public Sprite itemPicture;

		public string displayName;

		public int cost;

		public string[] bundledItems;

		public bool canTryOn;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass90_0
	{
		public CosmeticsController _003C_003E4__this;

		public string itemToBuyID;

		internal void _003CCheckIfMyCosmeticsUpdated_003Eb__0(GetSharedGroupDataResult result)
		{
		}

		internal void _003CCheckIfMyCosmeticsUpdated_003Eb__1(PlayFabError error)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CCheckIfMyCosmeticsUpdated_003Ed__90 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CosmeticsController _003C_003E4__this;

		public string itemToBuyID;

		private _003C_003Ec__DisplayClass90_0 _003C_003E8__1;

		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CCheckIfMyCosmeticsUpdated_003Ed__90(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CCheckCanGetDaily_003Ed__98 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CosmeticsController _003C_003E4__this;

		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CCheckCanGetDaily_003Ed__98(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetMyDaily_003Ed__99 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CosmeticsController _003C_003E4__this;

		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetMyDaily_003Ed__99(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	public static CosmeticsController instance;

	public List<CosmeticItem> allCosmetics;

	public Dictionary<string, CosmeticItem> allCosmeticsDict;

	public Dictionary<string, string> allCosmeticsItemIDsfromDisplayNamesDict;

	public CosmeticItem nullItem;

	public string catalog;

	public GorillaComputer computer;

	private string[] tempStringArray;

	private CosmeticItem tempItem;

	public List<CatalogItem> catalogItems;

	public bool tryTwice;

	public CosmeticSet tryOnSet;

	public FittingRoomButton[] fittingRoomButtons;

	public CosmeticStand[] cosmeticStands;

	public List<CosmeticItem> currentCart;

	public PurchaseItemStages currentPurchaseItemStage;

	public CheckoutCartButton[] checkoutCartButtons;

	public PurchaseItemButton leftPurchaseButton;

	public PurchaseItemButton rightPurchaseButton;

	public Text purchaseText;

	public CosmeticItem itemToBuy;

	public HeadModel checkoutHeadModel;

	private List<string> playerIDList;

	private bool foundCosmetic;

	private int attempts;

	private string finalLine;

	public Wardrobe[] wardrobes;

	public List<CosmeticItem> unlockedCosmetics;

	public List<CosmeticItem> unlockedHats;

	public List<CosmeticItem> unlockedFaces;

	public List<CosmeticItem> unlockedBadges;

	public int[] cosmeticsPages;

	private List<CosmeticItem>[] itemLists;

	private int wardrobeType;

	public CosmeticSet currentWornSet;

	public string concatStringCosmeticsAllowed;

	public Text atmText;

	public string currentAtmString;

	public Text infoText;

	public Text earlyAccessText;

	public Text[] purchaseButtonText;

	public Text dailyText;

	public ATMStages currentATMStage;

	public Text atmButtonsText;

	public int currencyBalance;

	public string currencyName;

	public PurchaseCurrencyButton[] purchaseCurrencyButtons;

	public Text currencyBoardText;

	public Text currencyBoxText;

	public string startingCurrencyBoxTextString;

	public string successfulCurrencyPurchaseTextString;

	public int numShinyRocksToBuy;

	public float shinyRocksCost;

	public string itemToPurchase;

	public bool confirmedDidntPlayInBeta;

	public bool playedInBeta;

	public bool gotMyDaily;

	public bool checkedDaily;

	public string currentPurchaseID;

	public bool hasPrice;

	private int searchIndex;

	private int iterator;

	private CosmeticItem cosmeticItemVar;

	public EarlyAccessButton earlyAccessButton;

	public DateTime currentTime;

	public string lastDailyLogin;

	public UserDataRecord userDataRecord;

	public int secondsUntilTomorrow;

	public float secondsToWaitToCheckDaily;

	private string returnString;

	private string[] returnStringArray;

	protected Callback<MicroTxnAuthorizationResponse_t> m_MicroTxnAuthorizationResponse;

	public void Awake()
	{
	}

	public void Update()
	{
	}

	public void PressFittingRoomButton(FittingRoomButton pressedFittingRoomButton)
	{
	}

	public void PressCosmeticStandButton(CosmeticStand pressedStand)
	{
	}

	public void PressWardrobeItemButton(CosmeticItem cosmeticItem)
	{
	}

	public void PressWardrobeFunctionButton(string function)
	{
	}

	public void PressCheckoutCartButton(CheckoutCartButton pressedCheckoutCartButton)
	{
	}

	public void PressPurchaseItemButton(PurchaseItemButton pressedPurchaseItemButton)
	{
	}

	public void PressEarlyAccessButton()
	{
	}

	public void ProcessPurchaseItemState(string buttonSide)
	{
	}

	public void FormattedPurchaseText(string finalLineVar)
	{
	}

	public void PurchaseItem()
	{
	}

	private void UnlockItem(string itemIdToUnlock)
	{
	}

	[IteratorStateMachine(typeof(_003CCheckIfMyCosmeticsUpdated_003Ed__90))]
	private IEnumerator CheckIfMyCosmeticsUpdated(string itemToBuyID)
	{
		return null;
	}

	public void UpdateWardrobeModelsAndButtons()
	{
	}

	public void UpdateShoppingCart()
	{
	}

	public CosmeticItem GetItemFromDict(string itemID)
	{
		return default(CosmeticItem);
	}

	public string GetItemNameFromDisplayName(string displayName)
	{
		return null;
	}

	public bool AnyMatch(CosmeticSet set, CosmeticItem item)
	{
		return false;
	}

	public void Initialize()
	{
	}

	public void GetLastDailyLogin()
	{
	}

	[IteratorStateMachine(typeof(_003CCheckCanGetDaily_003Ed__98))]
	private IEnumerator CheckCanGetDaily()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetMyDaily_003Ed__99))]
	private IEnumerator GetMyDaily()
	{
		return null;
	}

	public void GetUserCosmeticsAllowed()
	{
	}

	public void ProcessATMState(string currencyButton)
	{
	}

	public void SwitchToStage(ATMStages newStage)
	{
	}

	public void PressCurrencyPurchaseButton(string currencyPurchaseSize)
	{
	}

	private void OnMicroTxnAuthorizationResponse(MicroTxnAuthorizationResponse_t pCallback)
	{
	}

	public string[] SetToStringArray(CosmeticSet set)
	{
		return null;
	}

	public void UpdateCurrencyBoard()
	{
	}

	public void GetCurrencyBalance()
	{
	}

	public void LeaveSystemMenu()
	{
	}
}
