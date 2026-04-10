const CDN = "https://ddragon.leagueoflegends.com/cdn";
const DEFAULT_VERSION = "14.24.1";

export const ddragon = {
  championIcon: (championName: string, version = DEFAULT_VERSION) =>
    `${CDN}/${version}/img/champion/${championName}.png`,

  profileIcon: (iconId: number, version = DEFAULT_VERSION) =>
    `${CDN}/${version}/img/profileicon/${iconId}.png`,

  itemIcon: (itemId: number, version = DEFAULT_VERSION) =>
    `${CDN}/${version}/img/item/${itemId}.png`,
};
