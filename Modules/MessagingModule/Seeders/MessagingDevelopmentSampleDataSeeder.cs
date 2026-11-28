using DotNetSkeleton.Modules.AuthModule.Entities;
using DotNetSkeleton.Modules.AuthModule.Enums;
using DotNetSkeleton.Modules.MessagingModule.Entities;
using DotNetSkeleton.Shared.Persistence;
using DotNetSkeleton.Shared.Persistence.Seeders;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace DotNetSkeleton.Modules.MessagingModule.Seeders;

public sealed class MessagingDevelopmentSampleDataSeeder(
    IWebHostEnvironment environment,
    ILogger<MessagingDevelopmentSampleDataSeeder> logger) : ISeeder
{
    private const int SampleUserCount = 60;
    private const int ConversationOrder = 10;

    private static readonly string[] SamplePhones = Enumerable.Range(0, SampleUserCount)
        .Select(index => $"+1202555{100 + index:0000}")
        .ToArray();

    private static readonly ConversationFixture[] ConversationFixtures =
    [
        new(0, 1,
        [
            new("Chào bạn, mình muốn hỏi thêm về ca phục vụ cuối tuần.", false),
            new("Chào bạn, ca bắt đầu lúc 8 giờ sáng thứ Bảy tại sảnh chính.", false),
            new("Mình có thể đến sớm khoảng 15 phút để nhận hướng dẫn không?", true),
            new("Được nhé, mình sẽ gửi hướng dẫn nhận ca trước một ngày.", true),
            new("Cảm ơn bạn, mình xác nhận tham gia ca này.", false)
        ]),
        new(2, 3,
        [
            new("Mình đã hoàn thành ca đóng gói hôm qua, bạn kiểm tra giúp giờ công nhé.", false),
            new("Mình nhận được thông tin rồi, để mình đối chiếu bảng chấm công.", false),
            new("Mình gửi ảnh phiếu bàn giao ở đây để bạn tiện kiểm tra.", true,
                "https://example.test/development/messaging/conversation-02/message-03.jpg"),
            new("Mình đã xem ảnh, giờ công đã được cập nhật đầy đủ.", true),
            new("Vâng, cảm ơn bạn đã xác nhận.", false)
        ]),
        new(4, 5,
        [
            new("Địa chỉ nhận ca kiểm kê là cổng nào của siêu thị vậy bạn?", false),
            new("Bạn đến cổng nhân viên ở đường Nguyễn Trãi nhé.", false),
            new("Mình gửi sơ đồ vị trí cổng để bạn dễ tìm.", true,
                "https://example.test/development/messaging/conversation-03/message-03.jpg"),
            new("Mình xem được rồi, hẹn gặp bạn lúc 7 giờ tối.", true),
            new("Hẹn gặp bạn, nhớ mang theo thẻ nhân viên tạm nhé.", false),
            new("Mình đã rõ, cảm ơn bạn.", true)
        ]),
        new(6, 7,
        [
            new("Mình muốn ứng tuyển ca hỗ trợ hội thảo ngày mai.", false),
            new("Ca vẫn còn chỗ. Bạn có thể có mặt lúc 13 giờ không?", false),
            new("Được, mình sẽ đến trước giờ bắt đầu.", true),
            new("Tốt quá, khi đến bạn nhắn mình ở quầy lễ tân nhé.", true),
            new("Mình đã lưu thông tin và sẽ nhắn khi tới nơi.", false)
        ]),
        new(8, 9,
        [
            new("Mình đã nhận được khoản thanh toán cho ca hôm Chủ nhật.", false),
            new("Cảm ơn bạn đã xác nhận. Mình đã cập nhật trạng thái hoàn tất.", false),
            new("Mình gửi lại ảnh biên nhận để đối chiếu hồ sơ nhé.", true,
                "https://example.test/development/messaging/conversation-05/message-03.jpg"),
            new("Đã nhận được, thông tin đã khớp rồi.", true),
            new("Cảm ơn bạn, chúc bạn một ngày tốt lành.", false)
        ]),
        new(10, 11,
        [
            new("Bạn cho mình hỏi ca phụ bếp có cần chuẩn bị dụng cụ cá nhân không?", false),
            new("Bên mình chuẩn bị dụng cụ, bạn chỉ cần mặc giày kín mũi.", false),
            new("Mình đã rõ. Ca có giờ nghỉ giữa buổi không?", true),
            new("Có nghỉ 20 phút lúc 10 giờ, mình sẽ phổ biến khi nhận ca.", true),
            new("Vâng, mình xác nhận nhận ca sáng thứ Hai.", false)
        ]),
        new(12, 13,
        [
            new("Mình đã đến địa điểm nhưng chưa thấy người phụ trách.", false),
            new("Bạn đang đứng ở khu vực nào? Mình sẽ ra đón.", false),
            new("Mình đang ở cửa bên trái, gần bảng thông tin.", true),
            new("Mình thấy bạn rồi, chờ mình một chút nhé.", true),
            new("Mình gặp được bạn rồi, cảm ơn nhé.", false)
        ]),
        new(14, 15,
        [
            new("Mình gửi ảnh khu vực tập kết hàng để xác nhận đúng vị trí.", false,
                "https://example.test/development/messaging/conversation-08/message-01.jpg"),
            new("Đúng khu vực đó rồi, nhóm mình sẽ tập trung cạnh cửa kho số 2.", false),
            new("Mình sẽ có mặt trước 10 phút để nhận phân công.", true),
            new("Cảm ơn bạn, mình đã ghi nhận lịch của bạn.", true),
            new("Hẹn gặp lại bạn vào sáng mai.", false)
        ])
    ];

    public int Order => ConversationOrder;

    public async Task<int> SeedAsync(AppDbContext context)
    {
        if (!environment.IsDevelopment())
            return 0;

        var users = await context.Users
            .Where(user =>
                SamplePhones.Contains(user.Phone) &&
                user.Role == UserRole.User)
            .OrderBy(user => user.Id)
            .ToListAsync();

        var usersByFixtureIndex = users
            .ToDictionary(user => Array.IndexOf(SamplePhones, user.Phone));
        var activeUsersByFixtureIndex = usersByFixtureIndex
            .Where(pair => pair.Value.IsActive)
            .ToDictionary(pair => pair.Key, pair => pair.Value);

        if (activeUsersByFixtureIndex.Count < 2)
        {
            logger.LogInformation("Messaging sample data skipped because fewer than two active user fixtures exist.");
            return 0;
        }

        var userIds = users.Select(user => user.Id).ToArray();
        var existingPairs = await context.Conversations
            .AsNoTracking()
            .Where(conversation =>
                userIds.Contains(conversation.UserAId) &&
                userIds.Contains(conversation.UserBId))
            .Select(conversation => new { conversation.UserAId, conversation.UserBId })
            .ToListAsync();
        var existingPairKeys = existingPairs
            .Select(pair => NormalizePair(pair.UserAId, pair.UserBId))
            .ToHashSet();

        var conversations = new List<ConversationEntity>();
        var now = DateTimeOffset.UtcNow;

        for (var fixtureIndex = 0; fixtureIndex < ConversationFixtures.Length; fixtureIndex++)
        {
            var fixture = ConversationFixtures[fixtureIndex];
            if (!activeUsersByFixtureIndex.TryGetValue(fixture.UserAIndex, out var userA) ||
                !activeUsersByFixtureIndex.TryGetValue(fixture.UserBIndex, out var userB))
                continue;

            if (!existingPairKeys.Add(NormalizePair(userA.Id, userB.Id)))
                continue;

            var conversation = new ConversationEntity
            {
                UserAId = userA.Id,
                UserBId = userB.Id
            };
            AddMessages(conversation, userA, userB, fixture.Messages, fixtureIndex, now);
            conversations.Add(conversation);
        }

        if (conversations.Count == 0)
        {
            logger.LogInformation("Messaging sample data skipped because all configured conversations already exist.");
            return 0;
        }

        await context.Conversations.AddRangeAsync(conversations);
        await context.SaveChangesAsync();

        var seededMessages = conversations.Sum(conversation => conversation.Messages.Count);
        var seededImages = conversations
            .SelectMany(conversation => conversation.Messages)
            .Sum(message => message.Images.Count);
        logger.LogInformation(
            "Development messaging sample data: added {ConversationCount} conversation(s), {MessageCount} message(s), and {ImageCount} image(s).",
            conversations.Count,
            seededMessages,
            seededImages);

        return conversations.Count + seededMessages + seededImages;
    }

    private static void AddMessages(
        ConversationEntity conversation,
        UserEntity userA,
        UserEntity userB,
        IReadOnlyList<MessageFixture> fixtures,
        int conversationIndex,
        DateTimeOffset now)
    {
        var earliestMessageAt = userA.CreatedAt > userB.CreatedAt ? userA.CreatedAt : userB.CreatedAt;
        var firstMessageAt = now.AddDays(-1 - conversationIndex * 2);
        if (firstMessageAt <= earliestMessageAt)
            firstMessageAt = earliestMessageAt.AddMinutes(1);

        MessageEntity? previousMessage = null;
        for (var messageIndex = 0; messageIndex < fixtures.Count; messageIndex++)
        {
            var fixture = fixtures[messageIndex];
            var message = new MessageEntity
            {
                Conversation = conversation,
                SenderId = messageIndex % 2 == 0 ? userA.Id : userB.Id,
                Content = fixture.Content,
                CreatedAt = firstMessageAt.AddMinutes(messageIndex * 4)
            };

            if (fixture.IsReply && previousMessage is not null)
                message.ReplyToMessage = previousMessage;

            if (fixture.Image is not null)
            {
                message.Images.Add(new MessageImageEntity
                {
                    Message = message,
                    Image = fixture.Image
                });
            }

            conversation.Messages.Add(message);
            previousMessage = message;
        }
    }

    private static (int First, int Second) NormalizePair(int first, int second) =>
        first < second ? (first, second) : (second, first);

    private sealed record ConversationFixture(
        int UserAIndex,
        int UserBIndex,
        IReadOnlyList<MessageFixture> Messages);

    private sealed record MessageFixture(string Content, bool IsReply, string? Image = null);
}
